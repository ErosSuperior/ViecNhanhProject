using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Staff;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "STAFF,ADMIN")]
    public class StaffController : Controller
    {
        private readonly AppDbContext _context;

        public StaffController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // Get queue counts
            var pendingIdentity = await _context.CitizenIdentities
                .CountAsync(c => c.VerificationStatus == "PENDING");

            var pendingBusiness = await _context.EmployerProfiles
                .CountAsync(e => e.VerificationStatus == "PENDING");

            var pendingJobs = await _context.Jobs
                .CountAsync(j => j.ModerationStatus == "UNDER_REVIEW");

            var openReports = await _context.Reports
                .CountAsync(r => r.Status == "OPEN");

            // Get recent activity (last 10 items)
            var recentIdentityVerificationsData = await _context.CitizenIdentities
                .Where(c => c.VerificationStatus != "PENDING" && c.VerifiedAt.HasValue)
                .OrderByDescending(c => c.VerifiedAt)
                .Take(5)
                .Select(c => new { c.FullName, VerifiedAt = c.VerifiedAt!.Value })
                .ToListAsync();
            
            var recentIdentityVerifications = recentIdentityVerificationsData
                .Select(c => new ActivityItemViewModel
                {
                    Type = "IDENTITY_VERIFICATION",
                    Description = $"Xác minh CCCD cho {c.FullName}",
                    CreatedAt = c.VerifiedAt,
                    TimeAgo = GetTimeAgo(c.VerifiedAt)
                })
                .ToList();

            var recentBusinessVerificationsData = await _context.EmployerProfiles
                .Where(e => e.VerificationStatus != "PENDING" && e.VerifiedAt.HasValue)
                .OrderByDescending(e => e.VerifiedAt)
                .Take(5)
                .Select(e => new { e.BusinessName, VerifiedAt = e.VerifiedAt!.Value })
                .ToListAsync();
            
            var recentBusinessVerifications = recentBusinessVerificationsData
                .Select(e => new ActivityItemViewModel
                {
                    Type = "BUSINESS_VERIFICATION",
                    Description = $"Xác minh doanh nghiệp: {e.BusinessName}",
                    CreatedAt = e.VerifiedAt,
                    TimeAgo = GetTimeAgo(e.VerifiedAt)
                })
                .ToList();

            var allActivities = recentIdentityVerifications
                .Concat(recentBusinessVerifications)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToList();

            var viewModel = new StaffDashboardViewModel
            {
                QueueCounts = new QueueCountsViewModel
                {
                    PendingIdentityVerifications = pendingIdentity,
                    PendingBusinessVerifications = pendingBusiness,
                    PendingJobModerations = pendingJobs,
                    OpenReports = openReports
                },
                RecentActivity = new RecentActivityViewModel
                {
                    Items = allActivities
                }
            };

            return View(viewModel);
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
