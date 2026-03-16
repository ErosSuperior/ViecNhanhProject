using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Application.Interfaces;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Services;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    [Route("employer/jobs")]
    public class EmployerJobsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ISubscriptionLimitService _subscriptionLimitService;
        private readonly FlashJobNotificationService _flashJobService;
        private readonly ITrustScoreService _trustScoreService;
        private readonly ILogger<EmployerJobsController> _logger;
        private readonly IFileStorageService _fileStorage;

        public EmployerJobsController(
            AppDbContext context,
            IWebHostEnvironment environment,
            ISubscriptionLimitService subscriptionLimitService,
            FlashJobNotificationService flashJobService,
            ITrustScoreService trustScoreService,
            ILogger<EmployerJobsController> logger,
            IFileStorageService fileStorage)
        {
            _context = context;
            _environment = environment;
            _subscriptionLimitService = subscriptionLimitService;
            _flashJobService = flashJobService;
            _trustScoreService = trustScoreService;
            _logger = logger;
            _fileStorage = fileStorage;
        }

        [HttpGet]
        [Route("")]  // Matches: /employer/jobs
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

            return View("~/Views/Employer/JobList.cshtml", viewModel);
        }

        [HttpGet]
        [Route("create")]  // Matches: /employer/jobs/create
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

            return View("~/Views/Employer/JobCreate.cshtml", viewModel);
        }

        [HttpPost]
        [Route("create")]  // Matches: POST /employer/jobs/create
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobViewModel model)
        {
            // Helper method to reload dropdown data
            async Task ReloadFormDataAsync()
            {
                model.Categories = await _context.JobCategories
                    .OrderBy(c => c.Name)
                    .Select(c => new JobCategoryViewModel { Id = c.Id, Name = c.Name })
                    .ToListAsync();
                model.AvailableSkills = await _context.Skills
                    .OrderBy(s => s.Name)
                    .Select(s => new SkillViewModel { Id = s.Id, Name = s.Name })
                    .ToListAsync();
            }

            try
            {
                // Validate ModelState
                if (!ModelState.IsValid)
                {
                    var validationErrors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList() })
                        .ToList();

                    var errorMessages = string.Join("; ", validationErrors.SelectMany(v => v.Errors));

                    _logger.LogWarning("Job creation failed - Validation errors: {Errors}", errorMessages);

                    TempData["ErrorMessage"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại các trường bắt buộc.";
                    TempData["ValidationErrors"] = System.Text.Json.JsonSerializer.Serialize(validationErrors);

                    await ReloadFormDataAsync();
                    return View("~/Views/Employer/JobCreate.cshtml", model);
                }

                var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                _logger.LogInformation("User {UserId} attempting to create a new job: {JobTitle}", userId, model.Title);

                // Check subscription limits for posting jobs
                var featureKey = model.IsFlashJob ? "FLASH_JOBS_PER_MONTH" : "POST_JOBS_PER_MONTH";

                var embeddedFeatureKey = "MAX_ACTIVE_JOBS";

                var hasFeature = await _subscriptionLimitService.HasFeatureAsync(userId, featureKey);

                hasFeature &= await _subscriptionLimitService.HasFeatureAsync(userId, embeddedFeatureKey);

                //if (!hasFeature)
                //{
                //    var noFeatureError = model.IsFlashJob
                //        ? "Gói của bạn không hỗ trợ đăng việc làm Flash. Vui lòng nâng cấp gói."
                //        : "Gói của bạn không hỗ trợ đăng việc làm. Vui lòng nâng cấp gói.";

                //    _logger.LogWarning("Job creation failed - User {UserId} does not have feature {FeatureKey}", userId, featureKey);

                //    TempData["ErrorMessage"] = noFeatureError;
                //    await ReloadFormDataAsync();
                //    return View("~/Views/Employer/JobCreate.cshtml", model);
                //}

                var usageInfo = await _subscriptionLimitService.GetFeatureUsageAsync(userId, featureKey);

                var usageInfoEmbedded = await _subscriptionLimitService.GetFeatureUsageAsync(userId, embeddedFeatureKey);

                //if (!usageInfo.CanUse || !usageInfoEmbedded.CanUse)
                //{
                //    var limitNumber = usageInfo.CanUse == true
                //                    ? usageInfoEmbedded.Limit + " việc đang hoạt động"  // Passed #1, so show #2's limit
                //                    : usageInfo.Limit + " tin/tháng";         // Failed #1, so show #1's limit

                //    var limitError = $"Bạn đã đạt giới hạn {limitNumber}. Vui lòng nâng cấp gói để đăng thêm.";
                //    _logger.LogWarning("Job creation failed - Subscription limit reached for user {UserId}. Limit: {Limit}, CurrentUsage: {CurrentUsage}",
                //        userId, usageInfo.Limit, usageInfo.CurrentUsage);

                //    TempData["ErrorMessage"] = limitError;
                //    await ReloadFormDataAsync();
                //    return View("~/Views/Employer/JobCreate.cshtml", model);
                //}

                // Validate business logic
                if (model.SalaryMin.HasValue && model.SalaryMax.HasValue && model.SalaryMin > model.SalaryMax)
                {
                    var salaryError = "Lương tối thiểu không được lớn hơn lương tối đa.";
                    _logger.LogWarning("Job creation failed - Invalid salary range: Min={SalaryMin}, Max={SalaryMax}",
                        model.SalaryMin, model.SalaryMax);

                    ModelState.AddModelError("SalaryMin", salaryError);
                    TempData["ErrorMessage"] = salaryError;
                    await ReloadFormDataAsync();
                    return View("~/Views/Employer/JobCreate.cshtml", model);
                }

                if (model.IsFlashJob && model.FlashDeadlineAt.HasValue && model.FlashDeadlineAt <= DateTime.Now)
                {
                    var deadlineError = "Hạn chót Flash Job phải là thời gian trong tương lai.";
                    _logger.LogWarning("Job creation failed - Invalid flash deadline: {FlashDeadline}", model.FlashDeadlineAt);

                    ModelState.AddModelError("FlashDeadlineAt", deadlineError);
                    TempData["ErrorMessage"] = deadlineError;
                    await ReloadFormDataAsync();
                    return View("~/Views/Employer/JobCreate.cshtml", model);
                }

                // Validate JobType is one of the allowed values
                var allowedJobTypes = new[] { "FULL_TIME", "CONTRACT", "FREELANCE", "TEMPORARY", "INTERN", "SHIFT", "HOURLY" };
                if (!allowedJobTypes.Contains(model.JobType))
                {
                    var jobTypeError = $"Loại công việc '{model.JobType}' không hợp lệ.";
                    _logger.LogWarning("Job creation failed - Invalid JobType '{JobType}' for user {UserId}", model.JobType, userId);

                    ModelState.AddModelError("JobType", jobTypeError);
                    TempData["ErrorMessage"] = jobTypeError;
                    await ReloadFormDataAsync();
                    return View("~/Views/Employer/JobCreate.cshtml", model);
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
                    SalaryUnit = "VND",
                    ShiftStart = model.ShiftStart,
                    ShiftEnd = model.ShiftEnd,
                    PositionsAvailable = model.PositionsAvailable,
                    PositionsFilled = 0,
                    IsFlashJob = model.IsFlashJob,
                    FlashDeadlineAt = model.FlashDeadlineAt,
                    Status = "OPEN",
                    ModerationStatus = "UNDER_REVIEW",
                    IsScamSuspected = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(model.ExpiryDays),
                    AddressText = model.CustomAddress
                };

                // Set location from coordinates or employer business location
                if (model.UseBusinessLocation)
                {
                    var employerProfile = await _context.EmployerProfiles
                        .FirstOrDefaultAsync(ep => ep.UserId == userId);
                    if (employerProfile?.BusinessLocation != null)
                    {
                        job.Location = employerProfile.BusinessLocation;
                        job.AddressText ??= employerProfile.AddressText;
                    }
                    else
                    {
                        _logger.LogInformation("User {UserId} has no business location set, using default HCM location", userId);
                        job.Location = new Point(106.660172, 10.762622) { SRID = 4326 };
                    }
                }
                else if (model.Latitude.HasValue && model.Longitude.HasValue)
                {
                    job.Location = new Point(model.Longitude.Value, model.Latitude.Value) { SRID = 4326 };
                }
                else
                {
                    job.Location = new Point(106.660172, 10.762622) { SRID = 4326 };
                }

                _context.Jobs.Add(job);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Job {JobId} created successfully by user {UserId}", job.Id, userId);

                // Handle file uploads
                if (model.Photos != null && model.Photos.Any())
                {
                    try
                    {
                        var uploadedCount = 0;
                        foreach (var photo in model.Photos)
                        {
                            if (photo.Length > 0)
                            {
                                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                                var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

                                if (!allowedExtensions.Contains(extension))
                                {
                                    _logger.LogWarning("Invalid file extension {Extension} for job {JobId}", extension, job.Id);
                                    continue;
                                }

                                if (photo.Length > 5 * 1024 * 1024)
                                {
                                    _logger.LogWarning("File size {Size} exceeds limit for job {JobId}", photo.Length, job.Id);
                                    continue;
                                }

                                var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}{extension}";

                                using (var ms = new MemoryStream())
                                {
                                    await photo.CopyToAsync(ms);
                                    ms.Position = 0;

                                    // Upload via IFileStorageService (will try cloudinary accounts then fallback to local)
                                    var folder = $"jobs/{job.Id}";
                                    var url = await _fileStorage.UploadImageAsync(ms, fileName, folder);

                                    _context.JobMedia.Add(new JobMedium
                                    {
                                        JobId = job.Id,
                                        MediaType = "IMAGE",
                                        Url = url,
                                        CreatedAt = DateTime.UtcNow
                                    });

                                    uploadedCount++;
                                }
                            }
                        }

                        _logger.LogInformation("Uploaded {Count} photos for job {JobId}", uploadedCount, job.Id);
                    }
                    catch (Exception photoEx)
                    {
                        _logger.LogError(photoEx, "Error uploading photos for job {JobId}", job.Id);
                        // Continue without failing the job creation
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
                    _logger.LogInformation("Added {Count} required skills for job {JobId}", model.RequiredSkillIds.Count, job.Id);
                }

                await _context.SaveChangesAsync();

                // Increment subscription usage after successful job creation
                var featureKeyForIncrement = model.IsFlashJob ? "FLASH_JOBS_PER_MONTH" : "POST_JOBS_PER_MONTH";

                var embeddedFeatureKeyForIncrement = "MAX_ACTIVE_JOBS";

                await _subscriptionLimitService.IncrementUsageAsync(userId, embeddedFeatureKeyForIncrement);

                await _subscriptionLimitService.IncrementUsageAsync(userId, featureKeyForIncrement);

                // Schedule flash job notifications if this is a flash job
                if (model.IsFlashJob)
                {
                    _logger.LogInformation("Scheduling flash job notifications for job {JobId}", job.Id);
                    BackgroundJob.Enqueue(() => _flashJobService.SendFlashJobNotificationsAsync(job.Id, 5.0));
                }

                _logger.LogInformation("Job creation completed successfully. JobId: {JobId}, Title: {Title}, IsFlash: {IsFlash}",
                    job.Id, job.Title, model.IsFlashJob);

                TempData["SuccessMessage"] = "Đã đăng việc làm thành công!";
                return RedirectToAction("Details", new { id = job.Id });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while creating job for user. Inner: {InnerMessage}",
                    dbEx.InnerException?.Message);

                TempData["ErrorMessage"] = "Lỗi cơ sở dữ liệu khi tạo việc làm. Vui lòng thử lại sau.";
                TempData["ErrorDetails"] = dbEx.InnerException?.Message ?? dbEx.Message;

                await ReloadFormDataAsync();
                return View("~/Views/Employer/JobCreate.cshtml", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating job. Message: {Message}", ex.Message);

                TempData["ErrorMessage"] = "Đã xảy ra lỗi không mong muốn khi tạo việc làm. Vui lòng thử lại sau.";
                TempData["ErrorDetails"] = ex.Message;

                await ReloadFormDataAsync();
                return View("~/Views/Employer/JobCreate.cshtml", model);
            }
        }

        [HttpGet("{id}")]  // Already correct: /employer/jobs/{id}
        public async Task<IActionResult> Details(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var job = await _context.Jobs
                .Include(j => j.Category)
                .Include(j => j.JobRequiredSkills)
                .ThenInclude(jrs => jrs.Skill)
                .Include(j => j.JobMedia)
                .Include(j => j.Applications)
                .ThenInclude(a => a.Seeker)
                .ThenInclude(s => s.JobSeekerProfile)
                .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == userId);

            if (job == null)
                return NotFound();

            // Get job required skills
            var jobRequiredSkills = job.JobRequiredSkills.Select(jrs => jrs.SkillId).ToList();

            var applicants = job.Applications.Select(a =>
            {
                var matchingSkills = a.Seeker.JobSeekerSkills?
                    .Where(js => jobRequiredSkills.Contains(js.SkillId))
                    .Select(js => new SkillViewModel { Id = js.SkillId, Name = js.Skill?.Name ?? "" })
                    .ToList() ?? new List<SkillViewModel>();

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
                    Rating = null,
                    SkillMatchPercentage = skillMatchPercentage,
                    Skills = a.Seeker.JobSeekerSkills?.Take(5).Select(js => new SkillViewModel
                    {
                        Id = js.SkillId,
                        Name = js.Skill?.Name ?? ""
                    }).ToList() ?? new List<SkillViewModel>(),
                    MatchingSkills = matchingSkills,
                    ApplicationStatus = a.Status,
                    AppliedAt = a.AppliedAt,
                    SeekerNote = a.SeekerNote,
                    EmployerNote = a.EmployerNote
                };
            }).ToList();

            var statusCounts = job.Applications
                .GroupBy(a => a.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            var viewModel = new JobApplicationsViewModel
            {
                JobId = id,
                JobTitle = job.Title,
                CurrentStatus = null,
                Applicants = applicants,
                StatusCounts = statusCounts
            };

            return View("~/Views/Employer/JobApplications.cshtml", viewModel);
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

            return View("~/Views/Employer/JobApplications.cshtml", viewModel);
        }

        [HttpPost]
        [Route("AcceptApplication")]
        public async Task<IActionResult> AcceptApplication([FromBody] AcceptApplicationRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = await _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Seeker)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.Job.EmployerId == userId);

            if (application == null)
                return NotFound();

            // Check if job is still open and has available positions
            if (application.Job.Status != "OPEN")
                return BadRequest(new { success = false, message = "Công việc đã đóng" });

            if (application.Job.PositionsFilled >= application.Job.PositionsAvailable)
                return BadRequest(new { success = false, message = "Đã đủ số lượng tuyển" });

            application.Status = "ACCEPTED";
            application.AcceptedAt = DateTime.UtcNow;
            application.EmployerNote = request.EmployerNote;
            application.UpdatedAt = DateTime.UtcNow;

            // Increment positions filled
            application.Job.PositionsFilled++;
            application.Job.UpdatedAt = DateTime.UtcNow;

            // AUTO-CLOSE: Check if job is now full
            bool jobAutoClosedFlag = false;
            if (application.Job.PositionsFilled >= application.Job.PositionsAvailable)
            {
                application.Job.Status = "CLOSED";
                jobAutoClosedFlag = true;
            }

            await _context.SaveChangesAsync();

            // TODO: Send notification to job seeker about acceptance
            // TODO: Send SMS to job seeker with employer contact info

            var responseMessage = jobAutoClosedFlag
                ? "Đã chấp nhận ứng tuyển. Công việc đã đủ người và tự động đóng."
                : "Đã chấp nhận ứng tuyển";

            return Json(new
            {
                success = true,
                message = responseMessage,
                jobClosed = jobAutoClosedFlag,
                positionsFilled = application.Job.PositionsFilled,
                positionsAvailable = application.Job.PositionsAvailable
            });
        }

        [HttpPost]
        [Route("RejectApplication")]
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

        [HttpPost]
        public async Task<IActionResult> MarkApplicationCompleted([FromBody] MarkCompletedRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.Job.EmployerId == userId);

            if (application == null)
                return Json(new { success = false, message = "Không tìm thấy đơn ứng tuyển" });

            if (application.Status != "ACCEPTED")
                return Json(new { success = false, message = "Chỉ có thể đánh dấu hoàn thành cho đơn đã chấp nhận" });

            application.Status = "COMPLETED";
            application.CompletedAt = DateTime.UtcNow;
            application.UpdatedAt = DateTime.UtcNow;
            application.EmployerNote = request.EmployerNote;

            await _context.SaveChangesAsync();

            // Update trust score for seeker in background
            BackgroundJob.Enqueue(() => _trustScoreService.UpdateTrustScoreAsync(application.SeekerId));

            return Json(new { success = true, message = "Đã đánh dấu hoàn thành công việc" });
        }

        [HttpPost]
        public async Task<IActionResult> MarkApplicationNoShow([FromBody] MarkNoShowRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.Job.EmployerId == userId);

            if (application == null)
                return Json(new { success = false, message = "Không tìm thấy đơn ứng tuyển" });

            if (application.Status != "ACCEPTED")
                return Json(new { success = false, message = "Chỉ có thể đánh dấu không đến cho đơn đã chấp nhận" });

            application.Status = "NO_SHOW";
            application.UpdatedAt = DateTime.UtcNow;
            application.EmployerNote = request.Reason;

            await _context.SaveChangesAsync();

            // Update trust score for seeker in background (will reduce score due to no-show)
            BackgroundJob.Enqueue(() => _trustScoreService.UpdateTrustScoreAsync(application.SeekerId));

            return Json(new { success = true, message = "Đã đánh dấu ứng viên không đến làm" });
        }

        // POST: /employer/jobs/{id}/Close
        [HttpPost("{id}/Close")]
        public async Task<IActionResult> Close(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == userId && j.DeletedAt == null);

            if (job == null)
            {
                return Json(new { success = false, message = "Không tìm thấy việc làm" });
            }

            if (job.Status == "CLOSED")
            {
                return Json(new { success = false, message = "Việc làm đã đóng" });
            }

            job.Status = "CLOSED";
            job.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Job {JobId} closed by user {UserId}", id, userId);

            return Json(new { success = true, message = "Đã đóng việc làm" });
        }

        // DELETE: /employer/jobs/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var job = await _context.Jobs
                .Include(j => j.JobMedia)
                .FirstOrDefaultAsync(j => j.Id == id && j.EmployerId == userId && j.DeletedAt == null);

            if (job == null)
            {
                return Json(new { success = false, message = "Không tìm thấy việc làm" });
            }

            // Soft-delete the job
            job.DeletedAt = DateTime.UtcNow;
            job.Status = "CLOSED";
            job.UpdatedAt = DateTime.UtcNow;

            // TODO: If you want to remove job media from remote storage, implement deletion via _fileStorage here.
            // Example (pseudocode): foreach media in job.JobMedia -> await _fileStorage.DeleteAsync(media.Url);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Job {JobId} soft-deleted by user {UserId}", id, userId);

            return Json(new { success = true, message = "Đã xóa việc làm" });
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

    public class MarkCompletedRequest
    {
        public ulong ApplicationId { get; set; }
        public string? EmployerNote { get; set; }
    }

    public class MarkNoShowRequest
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
