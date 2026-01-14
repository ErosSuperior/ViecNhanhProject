using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.API.ViewModels.Shared;

namespace ViecNhanh.API.ViewComponents
{
    public class JobCardViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public JobCardViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(
            ulong jobId, 
            bool showActions = false, 
            string viewMode = "compact",
            double? userLatitude = null,
            double? userLongitude = null)
        {
            var job = await _context.Jobs
                .Include(j => j.Employer)
                .Include(j => j.Category)
                .Include(j => j.JobRequiredSkills)
                .FirstOrDefaultAsync(j => j.Id == jobId);

            if (job == null)
                return Content(string.Empty);

            // Build JobCardViewModel
            var viewModel = new JobCardViewModel
            {
                Id = job.Id,
                Title = job.Title,
                ShortDescription = TruncateDescription(job.Description, 150),
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                SalaryDisplay = FormatSalary(job.SalaryMin, job.SalaryMax),
                PositionsAvailable = job.PositionsAvailable,
                PositionsFilled = job.PositionsFilled,
                IsFlashJob = job.IsFlashJob,
                EmployerName = job.Employer.DisplayName ?? job.Employer.Email,
                CreatedAt = job.CreatedAt,
                TimeAgo = CalculateTimeAgo(job.CreatedAt),
                Latitude = null,  // Location data not in Job entity
                Longitude = null  // Location data not in Job entity
            };

            // Check employer verification status from job entity
            viewModel.EmployerVerified = job.EmployerVerified;

            // Get employer rating from trust score
            var trustScore = await _context.TrustScoreCaches
                .Where(t => t.UserId == job.EmployerId)
                .OrderByDescending(t => t.LastCalculatedAt)
                .FirstOrDefaultAsync();
            viewModel.EmployerRating = trustScore?.AverageRating;

            // Distance calculation removed - no location data in Job entity
            // If needed in future, can be added through JobLocation entity

            // Calculate skill match percentage if user is authenticated
            var skillMatchPercentage = 0.0;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claimsPrincipal = User as ClaimsPrincipal;
                var userIdClaim = claimsPrincipal?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userIdClaim) && ulong.TryParse(userIdClaim, out var userId))
                {
                    skillMatchPercentage = await CalculateSkillMatch(userId, jobId);
                }
            }

            var model = new JobCardComponentViewModel
            {
                Job = viewModel,
                ShowActions = showActions,
                ViewMode = viewMode,
                SkillMatchPercentage = skillMatchPercentage
            };

            return View(model);
        }

        private string TruncateDescription(string? description, int maxLength)
        {
            if (string.IsNullOrEmpty(description))
                return string.Empty;

            if (description.Length <= maxLength)
                return description;

            return description.Substring(0, maxLength) + "...";
        }

        private string FormatSalary(decimal? min, decimal? max)
        {
            if (!min.HasValue && !max.HasValue)
                return "Thỏa thuận";

            if (!min.HasValue)
                return $"Đến {max!.Value:N0} VND";

            if (!max.HasValue)
                return $"Từ {min.Value:N0} VND";

            return $"{min.Value:N0} - {max.Value:N0} VND";
        }

        private string CalculateTimeAgo(DateTime createdAt)
        {
            var timeSpan = DateTime.Now - createdAt;

            if (timeSpan.TotalMinutes < 1)
                return "Vừa xong";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} phút trước";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} giờ trước";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} ngày trước";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)} tuần trước";
            if (timeSpan.TotalDays < 365)
                return $"{(int)(timeSpan.TotalDays / 30)} tháng trước";

            return $"{(int)(timeSpan.TotalDays / 365)} năm trước";
        }

        /// <summary>
        /// Calculate distance between two coordinates using Haversine formula
        /// </summary>
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth's radius in kilometers

            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private double ToRadians(double angle)
        {
            return angle * Math.PI / 180.0;
        }

        /// <summary>
        /// Calculate skill match percentage between user's skills and job requirements
        /// </summary>
        private async Task<double> CalculateSkillMatch(ulong userId, ulong jobId)
        {
            // Get job required skills
            var jobSkills = await _context.JobRequiredSkills
                .Where(jrs => jrs.JobId == jobId)
                .Select(jrs => jrs.SkillId)
                .ToListAsync();

            if (!jobSkills.Any())
                return 0.0;

            // Get user's skills
            var userSkills = await _context.JobSeekerSkills
                .Where(jss => jss.UserId == userId)
                .Select(jss => jss.SkillId)
                .ToListAsync();

            if (!userSkills.Any())
                return 0.0;

            // Calculate match percentage
            var matchingSkills = jobSkills.Intersect(userSkills).Count();
            var matchPercentage = (double)matchingSkills / jobSkills.Count * 100;

            return Math.Round(matchPercentage, 0);
        }
    }

    public class JobCardComponentViewModel
    {
        public JobCardViewModel Job { get; set; } = new();
        public bool ShowActions { get; set; }
        public string ViewMode { get; set; } = "compact";
        public double SkillMatchPercentage { get; set; }
    }
}
