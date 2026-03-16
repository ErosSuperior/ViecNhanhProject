using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.ViewComponents
{
    [Authorize]
    public class RecommendedJobsViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public RecommendedJobsViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 5)
        {
            var claimsPrincipal = User as ClaimsPrincipal;
            var userIdClaim = claimsPrincipal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Content(string.Empty);

            var userId = ulong.Parse(userIdClaim);

            // Get user's skills
            var userSkills = await _context.JobSeekerSkills
                .Where(js => js.UserId == userId)
                .Select(js => js.SkillId)
                .ToListAsync();

            // Get recommended jobs based on skills match
            var recommendedJobs = await _context.Jobs
                .Where(j => j.Status == "OPEN" && j.DeletedAt == null)
                .Include(j => j.Employer)
                .Include(j => j.JobRequiredSkills)
                .ThenInclude(jrs => jrs.Skill)
                .OrderByDescending(j => j.CreatedAt)
                .Take(count * 2) // Get more to filter
                .ToListAsync();

            // Calculate skill match and sort
            var jobsWithMatch = recommendedJobs.Select(j =>
            {
                var requiredSkillIds = j.JobRequiredSkills.Select(jrs => jrs.SkillId).ToList();
                var matchingSkills = userSkills.Intersect(requiredSkillIds).Count();
                var matchPercentage = requiredSkillIds.Any() 
                    ? (double)matchingSkills / requiredSkillIds.Count * 100 
                    : 0;

                return new { Job = j, MatchPercentage = matchPercentage };
            })
            .OrderByDescending(x => x.MatchPercentage)
            .ThenByDescending(x => x.Job.CreatedAt)
            .Take(count)
            .Select(x => x.Job)
            .ToList();

            // Get employer profiles
            var employerIds = jobsWithMatch.Select(j => j.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var jobCards = jobsWithMatch.Select(j =>
            {
                var profile = employerProfiles.GetValueOrDefault(j.EmployerId);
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

            return View(jobCards);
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
