using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Home;
using ViecNhanh.API.ViewModels.Shared;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latestJobs = await _context.Jobs
                .Where(j => j.Status == "OPEN" && j.ModerationStatus == "NORMAL")
                .Include(j => j.Employer)
                .OrderByDescending(j => j.CreatedAt)
                .Take(6)
                .ToListAsync();
            
            // Load employer profiles separately
            var employerIds = latestJobs.Select(j => j.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var categories = await _context.JobCategories
                .OrderBy(c => c.Name)
                .ToListAsync();

            var stats = new HomeStatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalJobs = await _context.Jobs.CountAsync(j => j.Status == "OPEN" && j.ModerationStatus == "NORMAL"),
                TotalApplications = await _context.Applications.CountAsync()
            };

            var jobCards = latestJobs.Select(j => 
            {
                var profile = employerProfiles.GetValueOrDefault(j.EmployerId);
                return new JobCardViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    ShortDescription = j.Description.Length > 150 
                        ? j.Description.Substring(0, 150) + "..." 
                        : j.Description,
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

            var slidebars = await _context.Slidebars
                .Where(s => s.IsActive && (s.StartTime == null || s.StartTime <= DateTime.Now) && (s.EndTime == null || s.EndTime >= DateTime.Now))
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            var viewModel = new HomeViewModel
            {
                LatestJobs = jobCards,
                Categories = categories,
                Stats = stats,
                Slidebars = slidebars
            };

            return View("Homepage", viewModel);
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
