using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Profile;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IFileStorageService _fileStorage;

        public ProfileController(
            AppDbContext context, 
            IWebHostEnvironment environment,
            IFileStorageService fileStorage)
        {
            _context = context;
            _environment = environment;
            _fileStorage = fileStorage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? tab = "basic")
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var user = await _context.Users
                .Include(u => u.JobSeekerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            var profile = user.JobSeekerProfile ?? new JobSeekerProfile { UserId = userId };

            // Get skills
            var allSkills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();
            var userSkills = await _context.JobSeekerSkills
                .Where(js => js.UserId == userId)
                .Include(js => js.Skill)
                .ToListAsync();

            // Get availability
            var availability = await _context.JobSeekerAvailabilities
                .Where(jsa => jsa.UserId == userId)
                .OrderBy(jsa => jsa.DayOfWeek)
                .ToListAsync();

            var dayNames = new[] { "Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7" };
            var availabilitySlots = Enumerable.Range(0, 7).Select(day => 
            {
                var avail = availability.FirstOrDefault(a => a.DayOfWeek == (byte)day);
                return new AvailabilitySlotViewModel
                {
                    DayOfWeek = (byte)day,
                    DayName = dayNames[day],
                    StartTime = avail?.StartTime,
                    EndTime = avail?.EndTime,
                    IsActive = avail != null && (avail.IsActive ?? false)
                };
            }).ToList();

            // Get work history
            var completedApplications = await _context.Applications
                .Where(a => a.SeekerId == userId && a.Status == "COMPLETED")
                .Include(a => a.Job)
                .ThenInclude(j => j.Employer)
                .OrderByDescending(a => a.CompletedAt)
                .Take(20)
                .ToListAsync();

            var employerIds = completedApplications.Select(a => a.Job.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var reviews = await _context.Reviews
                .Where(r => r.ToUserId == userId)
                .Include(r => r.Job)
                .OrderByDescending(r => r.CreatedAt)
                .Take(20)
                .ToListAsync();

            var viewModel = new JobSeekerProfileViewModel
            {
                ActiveTab = tab ?? "basic",
                UserVerifiedBadge = user.VerifiedBadge,
                BasicInfo = new BasicInfoViewModel
                {
                    DisplayName = user.DisplayName ?? "",
                    Email = user.Email,
                    Phone = user.Phone,
                    AvatarUrl = user.AvatarUrl,
                    Bio = profile.Bio,
                    EducationSummary = profile.EducationSummary
                },
                Skills = new SkillsViewModel
                {
                    AvailableSkills = allSkills,
                    UserSkills = userSkills.Select(us => new UserSkillViewModel
                    {
                        SkillId = us.SkillId,
                        SkillName = us.Skill.Name,
                        Level = us.Level,
                        LevelDisplay = us.Level.HasValue ? us.Level.Value switch
                        {
                            1 => "BEGINNER",
                            2 => "INTERMEDIATE",
                            3 => "ADVANCED",
                            4 => "EXPERT",
                            _ => "BEGINNER"
                        } : "BEGINNER"
                    }).ToList()
                },
                Availability = new AvailabilityViewModel
                {
                    Slots = availabilitySlots
                },
                Location = new LocationViewModel
                {
                    PreferredRadiusKm = profile.PreferredRadiusKm
                    // TODO: Get location from spatial data if available
                },
                WorkHistory = new WorkHistoryViewModel
                {
                    CompletedApplications = completedApplications.Select(a =>
                    {
                        var empProfile = employerProfiles.GetValueOrDefault(a.Job.EmployerId);
                        return new CompletedApplicationViewModel
                        {
                            Id = a.Id,
                            JobTitle = a.Job.Title,
                            EmployerName = empProfile?.BusinessName ?? a.Job.Employer.DisplayName ?? "N/A",
                            CompletedAt = a.CompletedAt ?? a.UpdatedAt
                        };
                    }).ToList(),
                    Reviews = reviews.Select(r => new ReviewViewModel
                    {
                        Id = r.Id,
                        JobTitle = r.Job?.Title ?? "N/A",
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt
                    }).ToList()
                }
            };

            return View("~/Views/Seeker/SeekerProfile.cshtml", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBasicInfo(BasicInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { tab = "basic" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.Users
                .Include(u => u.JobSeekerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            user.DisplayName = model.DisplayName;
            user.Phone = model.Phone;
            user.UpdatedAt = DateTime.UtcNow;

            var profile = user.JobSeekerProfile;
            if (profile == null)
            {
                profile = new JobSeekerProfile { UserId = userId };
                _context.JobSeekerProfiles.Add(profile);
            }

            profile.Bio = model.Bio;
            profile.EducationSummary = model.EducationSummary;
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật thông tin cơ bản";
            return RedirectToAction("Index", new { tab = "basic" });
        }

        [HttpPost]
        public async Task<IActionResult> UploadAvatar(IFormFile avatar)
        {
            if (avatar == null || avatar.Length == 0)
            {
                return BadRequest("Vui lòng chọn file ảnh");
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Chỉ chấp nhận file ảnh (jpg, jpeg, png, webp)");
            }

            if (avatar.Length > 5 * 1024 * 1024) // 5MB
            {
                return BadRequest("File không được vượt quá 5MB");
            }

            try
            {
                var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var user = await _context.Users.FindAsync(userId);
                
                if (user == null)
                {
                    return NotFound("Không tìm thấy người dùng");
                }

                // Delete old avatar if exists
                if (!string.IsNullOrEmpty(user.AvatarUrl))
                {
                    try
                    {
                        await _fileStorage.DeleteFileAsync(user.AvatarUrl);
                    }
                    catch (Exception ex)
                    {
                        // Log but don't fail if deletion fails
                        Console.WriteLine($"Failed to delete old avatar: {ex.Message}");
                    }
                }

                // Upload new avatar using FileStorageService (Cloudinary with local fallback)
                var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
                string avatarUrl;
                
                using (var stream = avatar.OpenReadStream())
                {
                    avatarUrl = await _fileStorage.UploadImageAsync(stream, fileName, "avatars");
                }

                // Update user record
                user.AvatarUrl = avatarUrl;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Json(new { success = true, url = avatarUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi upload avatar: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddSkill([FromBody] AddSkillRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            // Check max skills (20)
            var currentCount = await _context.JobSeekerSkills.CountAsync(js => js.UserId == userId);
            if (currentCount >= 20)
            {
                return BadRequest("Bạn chỉ có thể thêm tối đa 20 kỹ năng");
            }

            // Check if already exists
            var exists = await _context.JobSeekerSkills
                .AnyAsync(js => js.UserId == userId && js.SkillId == request.SkillId);
            
            if (exists)
            {
                return BadRequest("Kỹ năng này đã được thêm");
            }

            var levelValue = request.Level switch
            {
                "BEGINNER" => (byte?)1,
                "INTERMEDIATE" => (byte?)2,
                "ADVANCED" => (byte?)3,
                "EXPERT" => (byte?)4,
                _ => (byte?)1
            };

            var userSkill = new JobSeekerSkill
            {
                UserId = userId,
                SkillId = request.SkillId,
                Level = levelValue
            };

            _context.JobSeekerSkills.Add(userSkill);
            await _context.SaveChangesAsync();

            var skill = await _context.Skills.FindAsync(request.SkillId);
            return Json(new { success = true, skill = new { id = skill.Id, name = skill.Name, level = request.Level ?? "BEGINNER" } });
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveSkill(ulong skillId)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var userSkill = await _context.JobSeekerSkills
                .FirstOrDefaultAsync(js => js.UserId == userId && js.SkillId == skillId);
            
            if (userSkill == null)
                return NotFound();

            _context.JobSeekerSkills.Remove(userSkill);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAvailability([FromBody] UpdateAvailabilityRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            // Remove existing for this day
            var existing = await _context.JobSeekerAvailabilities
                .Where(jsa => jsa.UserId == userId && jsa.DayOfWeek == (byte)request.DayOfWeek)
                .ToListAsync();
            
            _context.JobSeekerAvailabilities.RemoveRange(existing);

            // Add new if active
            if (request.IsActive && request.StartTime.HasValue && request.EndTime.HasValue)
            {
                // Parse TimeSpan to TimeOnly
                var startTime = TimeOnly.FromTimeSpan(request.StartTime.Value);
                var endTime = TimeOnly.FromTimeSpan(request.EndTime.Value);
                
                var availability = new JobSeekerAvailability
                {
                    UserId = userId,
                    DayOfWeek = (byte)request.DayOfWeek,
                    StartTime = startTime,
                    EndTime = endTime,
                    IsActive = true
                };
                _context.JobSeekerAvailabilities.Add(availability);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateLocation([FromBody] LocationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var profile = await _context.JobSeekerProfiles.FindAsync(userId);
            
            if (profile == null)
            {
                profile = new JobSeekerProfile { UserId = userId };
                _context.JobSeekerProfiles.Add(profile);
            }

            profile.PreferredRadiusKm = model.PreferredRadiusKm;
            // TODO: Update spatial location if Latitude/Longitude provided
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }

    public class AddSkillRequest
    {
        public ulong SkillId { get; set; }
        public string? Level { get; set; }
    }

    public class UpdateAvailabilityRequest
    {
        public int DayOfWeek { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public bool IsActive { get; set; }
    }
}
