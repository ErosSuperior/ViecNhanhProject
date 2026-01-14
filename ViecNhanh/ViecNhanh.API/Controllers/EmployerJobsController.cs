using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class EmployerJobsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EmployerJobsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? status = null)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var query = _context.Jobs
                .Where(j => j.EmployerId == userId)
                .Include(j => j.Applications)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "ALL")
            {
                query = query.Where(j => j.Status == status);
            }

            var jobs = await query
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            var viewModel = new MyJobsViewModel
            {
                CurrentStatus = status,
                Jobs = jobs.Select(j => new JobManageViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    Status = j.Status,
                    PositionsAvailable = j.PositionsAvailable,
                    PositionsFilled = j.PositionsFilled,
                    ApplicationsCount = j.Applications.Count,
                    PendingApplicationsCount = j.Applications.Count(a => a.Status == "PENDING"),
                    CreatedAt = j.CreatedAt,
                    ExpiresAt = j.ExpiresAt,
                    IsFlashJob = j.IsFlashJob
                }).ToList(),
                StatusCounts = await _context.Jobs
                    .Where(j => j.EmployerId == userId)
                    .GroupBy(j => j.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Status, x => x.Count)
            };

            return View("Employer/JobList", viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.JobCategories
                .OrderBy(c => c.Name)
                .ToListAsync();

            var skills = await _context.Skills
                .OrderBy(s => s.Name)
                .ToListAsync();

            var viewModel = new CreateJobViewModel
            {
                Categories = categories.Select(c => new JobCategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList(),
                AvailableSkills = skills.Select(s => new SkillViewModel
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList()
            };

            return View("Employer/JobCreate", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload categories and skills
                model.Categories = await _context.JobCategories
                    .OrderBy(c => c.Name)
                    .Select(c => new JobCategoryViewModel { Id = c.Id, Name = c.Name })
                    .ToListAsync();
                model.AvailableSkills = await _context.Skills
                    .OrderBy(s => s.Name)
                    .Select(s => new SkillViewModel { Id = s.Id, Name = s.Name })
                    .ToListAsync();
                return View("Employer/JobCreate", model);
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // TODO: Check subscription limits
            // var canPost = await _subscriptionService.CheckFeatureLimit(userId, "POST_JOBS_PER_MONTH");
            // if (!canPost) return Forbid("Subscription limit reached");

            // Get employer location if UseBusinessLocation
            double? latitude = model.Latitude;
            double? longitude = model.Longitude;
            
            if (model.UseBusinessLocation)
            {
                var employerProfile = await _context.EmployerProfiles
                    .FirstOrDefaultAsync(ep => ep.UserId == userId);
                // TODO: Get location from employer profile spatial data
            }

            // Create job
            var job = new Job
            {
                EmployerId = userId,
                CategoryId = model.CategoryId,
                Title = model.Title,
                Description = model.Description,
                JobType = model.JobType,
                SalaryMin = model.SalaryMin,
                SalaryMax = model.SalaryMax,
                ShiftStart = model.ShiftStart,
                ShiftEnd = model.ShiftEnd,
                PositionsAvailable = model.PositionsAvailable,
                PositionsFilled = 0,
                IsFlashJob = model.IsFlashJob,
                FlashDeadlineAt = model.FlashDeadlineAt,
                Status = "OPEN",
                ModerationStatus = "PENDING",
                IsScamSuspected = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(model.ExpiryDays),
                AddressText = model.CustomAddress
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            // Handle file uploads
            if (model.Photos != null && model.Photos.Any())
            {
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "jobs", job.Id.ToString());
                Directory.CreateDirectory(uploadsPath);

                foreach (var photo in model.Photos)
                {
                    if (photo.Length > 0)
                    {
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
                        
                        if (allowedExtensions.Contains(extension) && photo.Length <= 5 * 1024 * 1024)
                        {
                            var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}{extension}";
                            var filePath = Path.Combine(uploadsPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await photo.CopyToAsync(stream);
                            }

                            _context.JobMedia.Add(new JobMedium
                            {
                                JobId = job.Id,
                                MediaType = "IMAGE",
                                Url = $"/uploads/jobs/{job.Id}/{fileName}",
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                    }
                }
            }

            // Add required skills
            if (model.RequiredSkillIds != null && model.RequiredSkillIds.Any())
            {
                foreach (var skillId in model.RequiredSkillIds)
                {
                    _context.JobRequiredSkills.Add(new JobRequiredSkill
                    {
                        JobId = job.Id,
                        SkillId = skillId
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã đăng việc làm thành công!";
            return RedirectToAction("Details", new { id = job.Id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var job = await _context.Jobs
                .Include(j => j.Category)
                .Include(j => j.JobRequiredSkills)
                .ThenInclude(jrs => jrs.Skill)
                .Include(j => j.JobMedia)
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == userId);

            if (job == null)
                return NotFound();

            var viewModel = new EmployerJobDetailsViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Status = job.Status,
                PositionsAvailable = job.PositionsAvailable,
                PositionsFilled = job.PositionsFilled,
                ApplicationsCount = job.Applications.Count,
                PendingApplicationsCount = job.Applications.Count(a => a.Status == "PENDING"),
                CreatedAt = job.CreatedAt,
                ExpiresAt = job.ExpiresAt
            };

            return View("Employer/JobApplications", viewModel);
        }

        [HttpGet("{jobId}/Applications")]
        public async Task<IActionResult> Applications(ulong jobId, string? status = null)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == jobId && j.EmployerId == userId);
            
            if (job == null)
                return NotFound();

            var applicationsQuery = _context.Applications
                .Where(a => a.JobId == jobId)
                .Include(a => a.Seeker)
                .ThenInclude(s => s.JobSeekerProfile)
                .Include(a => a.Seeker)
                .ThenInclude(s => s.JobSeekerSkills)
                .ThenInclude(js => js.Skill)
                .Include(a => a.Seeker)
                .ThenInclude(s => s.TrustScoreCache)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "ALL")
            {
                applicationsQuery = applicationsQuery.Where(a => a.Status == status);
            }

            var applications = await applicationsQuery
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            // Get job required skills
            var jobRequiredSkills = await _context.JobRequiredSkills
                .Where(jrs => jrs.JobId == jobId)
                .Select(jrs => jrs.SkillId)
                .ToListAsync();

            var applicants = applications.Select(a =>
            {
                var seekerSkills = a.Seeker.JobSeekerSkills.Select(js => js.SkillId).ToList();
                var matchingSkills = a.Seeker.JobSeekerSkills
                    .Where(js => jobRequiredSkills.Contains(js.SkillId))
                    .Select(js => new SkillViewModel { Id = js.SkillId, Name = js.Skill.Name })
                    .ToList();
                
                var skillMatchPercentage = jobRequiredSkills.Any() 
                    ? (int)((double)matchingSkills.Count / jobRequiredSkills.Count * 100)
                    : 0;

                return new ApplicantViewModel
                {
                    ApplicationId = a.Id,
                    SeekerId = a.SeekerId,
                    SeekerName = a.Seeker.DisplayName ?? a.Seeker.Email,
                    SeekerAvatar = a.Seeker.AvatarUrl,
                    IsVerified = a.Seeker.VerifiedBadge,
                    TrustScore = a.Seeker.TrustScoreCache?.TrustScore,
                    Rating = null, // TODO: Get from reviews
                    SkillMatchPercentage = skillMatchPercentage,
                    Skills = a.Seeker.JobSeekerSkills.Take(5).Select(js => new SkillViewModel
                    {
                        Id = js.SkillId,
                        Name = js.Skill.Name
                    }).ToList(),
                    MatchingSkills = matchingSkills,
                    ApplicationStatus = a.Status,
                    AppliedAt = a.AppliedAt,
                    SeekerNote = a.SeekerNote,
                    EmployerNote = a.EmployerNote
                };
            }).ToList();

            var statusCounts = await _context.Applications
                .Where(a => a.JobId == jobId)
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var viewModel = new JobApplicationsViewModel
            {
                JobId = jobId,
                JobTitle = job.Title,
                CurrentStatus = status,
                Applicants = applicants,
                StatusCounts = statusCounts
            };

            return View("Employer/JobApplications", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AcceptApplication([FromBody] AcceptApplicationRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.Job.EmployerId == userId);
            
            if (application == null)
                return NotFound();

            application.Status = "ACCEPTED";
            application.EmployerNote = request.EmployerNote;
            application.UpdatedAt = DateTime.UtcNow;

            // Increment positions filled if not already full
            if (application.Job.PositionsFilled < application.Job.PositionsAvailable)
            {
                application.Job.PositionsFilled++;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã chấp nhận ứng tuyển" });
        }

        [HttpPost]
        public async Task<IActionResult> RejectApplication([FromBody] RejectApplicationRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.Job.EmployerId == userId);
            
            if (application == null)
                return NotFound();

            application.Status = "REJECTED";
            application.EmployerNote = request.Reason;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã từ chối ứng tuyển" });
        }
    }

    public class AcceptApplicationRequest
    {
        public ulong ApplicationId { get; set; }
        public string? EmployerNote { get; set; }
    }

    public class RejectApplicationRequest
    {
        public ulong ApplicationId { get; set; }
        public string? Reason { get; set; }
    }

    public class MyJobsViewModel
    {
        public string? CurrentStatus { get; set; }
        public List<JobManageViewModel> Jobs { get; set; } = new();
        public Dictionary<string, int> StatusCounts { get; set; } = new();
    }

    public class JobManageViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public int ApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool IsFlashJob { get; set; }
    }

    public class EmployerJobDetailsViewModel
    {
        public ulong Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public uint PositionsAvailable { get; set; }
        public uint PositionsFilled { get; set; }
        public int ApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
