using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Dashboard;
using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            // Redirect based on role
            if (userRole == "EMPLOYER")
                return RedirectToAction("Dashboard", "Employer");
            if (userRole == "ADMIN")
                return RedirectToAction("Dashboard", "Admin");
            if (userRole == "STAFF")
                return RedirectToAction("Dashboard", "Staff");

            // Job Seeker Dashboard
            var user = await _context.Users
                .Include(u => u.JobSeekerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            // Calculate profile completion
            var profileCompletion = CalculateProfileCompletion(user);

            // Get recent applications (last 5)
            var recentApplications = await _context.Applications
                .Where(a => a.SeekerId == userId)
                .Include(a => a.Job)
                .ThenInclude(j => j.Employer)
                .OrderByDescending(a => a.AppliedAt)
                .Take(5)
                .ToListAsync();

            var employerIds = recentApplications.Select(a => a.Job.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var applicationCards = recentApplications.Select(a =>
            {
                var profile = employerProfiles.GetValueOrDefault(a.Job.EmployerId);
                return new ApplicationCardViewModel
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = a.Job.Title,
                    EmployerName = profile?.BusinessName ?? a.Job.Employer.DisplayName ?? "N/A",
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    TimeAgo = GetTimeAgo(a.AppliedAt)
                };
            }).ToList();

            // Get recommended jobs (based on skills - simplified for now)
            var userSkills = await _context.JobSeekerSkills
                .Where(js => js.UserId == userId)
                .Select(js => js.SkillId)
                .ToListAsync();

            var recommendedJobsQuery = _context.Jobs
                .Where(j => j.Status == "OPEN" && j.ModerationStatus == "NORMAL")
                .Include(j => j.Employer)
                .Include(j => j.JobRequiredSkills)
                .AsQueryable();

            if (userSkills.Any())
            {
                recommendedJobsQuery = recommendedJobsQuery
                    .Where(j => j.JobRequiredSkills.Any(jrs => userSkills.Contains(jrs.SkillId)));
            }

            var recommendedJobs = await recommendedJobsQuery
                .OrderByDescending(j => j.CreatedAt)
                .Take(6)
                .ToListAsync();

            var recEmployerIds = recommendedJobs.Select(j => j.EmployerId).Distinct().ToList();
            var recEmployerProfiles = await _context.EmployerProfiles
                .Where(ep => recEmployerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var jobCards = recommendedJobs.Select(j =>
            {
                var profile = recEmployerProfiles.GetValueOrDefault(j.EmployerId);
                return new JobCardViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    ShortDescription = j.Description.Length > 150 ? j.Description.Substring(0, 150) + "..." : j.Description,
                    SalaryMin = j.SalaryMin,
                    SalaryMax = j.SalaryMax,
                    SalaryDisplay = FormatSalary(j.SalaryMin, j.SalaryMax),
                    PositionsAvailable = j.PositionsAvailable,
                    PositionsFilled = j.PositionsFilled,
                    IsFlashJob = j.IsFlashJob,
                    EmployerVerified = profile?.VerificationStatus == "APPROVED",
                    EmployerName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
                    CreatedAt = j.CreatedAt,
                    TimeAgo = GetTimeAgo(j.CreatedAt)
                };
            }).ToList();

            // Get flash jobs nearby (if location available)
            var flashJobsNearby = new List<JobCardViewModel>();
            // TODO: Check if user has location set (may be in User table or separate location table)
            // For now, show flash jobs if profile exists
            if (user.JobSeekerProfile != null)
            {
                // TODO: Implement spatial query for nearby flash jobs
                // For now, just get recent flash jobs
                var flashJobs = await _context.Jobs
                    .Where(j => j.Status == "OPEN" && j.ModerationStatus == "NORMAL" && j.IsFlashJob && 
                                (!j.FlashDeadlineAt.HasValue || j.FlashDeadlineAt.Value > DateTime.UtcNow))
                    .Include(j => j.Employer)
                    .OrderByDescending(j => j.CreatedAt)
                    .Take(3)
                    .ToListAsync();

                var flashEmployerIds = flashJobs.Select(j => j.EmployerId).Distinct().ToList();
                var flashEmployerProfiles = await _context.EmployerProfiles
                    .Where(ep => flashEmployerIds.Contains(ep.UserId))
                    .ToDictionaryAsync(ep => ep.UserId);

                flashJobsNearby = flashJobs.Select(j =>
                {
                    var profile = flashEmployerProfiles.GetValueOrDefault(j.EmployerId);
                    return new JobCardViewModel
                    {
                        Id = j.Id,
                        Title = j.Title,
                        ShortDescription = j.Description.Length > 150 ? j.Description.Substring(0, 150) + "..." : j.Description,
                        SalaryMin = j.SalaryMin,
                        SalaryMax = j.SalaryMax,
                        SalaryDisplay = FormatSalary(j.SalaryMin, j.SalaryMax),
                        PositionsAvailable = j.PositionsAvailable,
                        PositionsFilled = j.PositionsFilled,
                        IsFlashJob = j.IsFlashJob,
                        EmployerVerified = profile?.VerificationStatus == "APPROVED",
                        EmployerName = profile?.BusinessName ?? j.Employer.DisplayName ?? "N/A",
                        CreatedAt = j.CreatedAt,
                        TimeAgo = GetTimeAgo(j.CreatedAt)
                    };
                }).ToList();
            }

            // Get stats
            var stats = new DashboardStatsViewModel
            {
                PendingApplications = await _context.Applications.CountAsync(a => a.SeekerId == userId && a.Status == "PENDING"),
                AcceptedApplications = await _context.Applications.CountAsync(a => a.SeekerId == userId && a.Status == "ACCEPTED"),
                CompletedJobs = await _context.Applications.CountAsync(a => a.SeekerId == userId && a.Status == "COMPLETED"),
                TotalApplications = await _context.Applications.CountAsync(a => a.SeekerId == userId)
            };

            // Get trust score
            var trustScore = await _context.TrustScoreCaches
                .FirstOrDefaultAsync(t => t.UserId == userId);

            var viewModel = new JobSeekerDashboardViewModel
            {
                UserProfile = new UserProfileSummary
                {
                    Id = user.Id,
                    DisplayName = user.DisplayName ?? "User",
                    AvatarUrl = user.AvatarUrl,
                    VerifiedBadge = user.VerifiedBadge,
                    TrustScore = trustScore
                },
                ProfileCompletionPercentage = profileCompletion,
                RecentApplications = applicationCards,
                RecommendedJobs = jobCards,
                FlashJobsNearby = flashJobsNearby,
                Stats = stats
            };

            return View("~/Views/Seeker/SeekerDashboard.cshtml", viewModel);
        }

        private int CalculateProfileCompletion(User user)
        {
            int score = 0;
            int maxScore = 0;

            // Basic info (40%)
            maxScore += 40;
            if (!string.IsNullOrEmpty(user.DisplayName)) score += 10;
            if (!string.IsNullOrEmpty(user.Email)) score += 10;
            if (!string.IsNullOrEmpty(user.Phone)) score += 10;
            if (!string.IsNullOrEmpty(user.AvatarUrl)) score += 10;

            // Profile (30%)
            maxScore += 30;
            if (user.JobSeekerProfile != null)
            {
                if (!string.IsNullOrEmpty(user.JobSeekerProfile.Bio)) score += 10;
                // Location check - may need to check User table or separate location
                // For now, check if PreferredRadiusKm is set (non-zero)
                if (user.JobSeekerProfile.PreferredRadiusKm > 0) score += 10;
                if (user.JobSeekerProfile.PreferredRadiusKm > 0) score += 10; // Location + radius
            }

            // Skills (20%)
            maxScore += 20;
            var skillsCount = _context.JobSeekerSkills.Count(js => js.UserId == user.Id);
            if (skillsCount > 0) score += Math.Min(20, skillsCount * 2);

            // Availability (10%)
            maxScore += 10;
            var availabilityCount = _context.JobSeekerAvailabilities.Count(jsa => jsa.UserId == user.Id);
            if (availabilityCount > 0) score += Math.Min(10, availabilityCount * 2);

            return maxScore > 0 ? (score * 100) / maxScore : 0;
        }

        private string FormatSalary(decimal? min, decimal? max)
        {
            if (min is null && max is null) return "Thỏa thuận";
            if (min is not null && max is not null)
                return $"{min.GetValueOrDefault():N0} - {max.GetValueOrDefault():N0} VND";
            if (min is not null)
                return $"Từ {min.GetValueOrDefault():N0} VND";
            return $"Đến {max.GetValueOrDefault():N0} VND";
        }

        private string GetTimeAgo(DateTime date)
        {
            var timeSpan = DateTime.UtcNow - date;
            if (timeSpan.TotalDays >= 30)
                return $"{(int)(timeSpan.TotalDays / 30)} tháng trước";
            if (timeSpan.TotalDays >= 1)
                return $"{(int)timeSpan.TotalDays} ngày trước";
            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours} giờ trước";
            if (timeSpan.TotalMinutes >= 1)
                return $"{(int)timeSpan.TotalMinutes} phút trước";
            return "Vừa xong";
        }
    }
}
