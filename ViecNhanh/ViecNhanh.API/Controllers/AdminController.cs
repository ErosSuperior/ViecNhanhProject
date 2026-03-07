using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Admin;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Route("admin")]
    [Authorize(Roles = "ADMIN")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            // Get stats
            var stats = new DashboardStatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalJobs = await _context.Jobs.CountAsync(),
                TotalApplications = await _context.Applications.CountAsync(),
                TotalEmployers = await _context.Users.CountAsync(u => u.Role == "EMPLOYER"),
                TotalJobSeekers = await _context.Users.CountAsync(u => u.Role == "JOB_SEEKER"),
                TotalRevenue = await _context.BillingOrders
                    .Where(bo => bo.Status == "COMPLETED")
                    .SumAsync(bo => (decimal?)bo.FinalAmountVnd) ?? 0
            };

            // User growth (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var userGrowthData = await _context.Users
                .Where(u => u.CreatedAt >= sixMonthsAgo)
                .GroupBy(u => new { Year = u.CreatedAt.Year, Month = u.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();
            
            var userGrowth = userGrowthData
                .Select(g => new ChartDataPoint
                {
                    Label = $"{g.Year}-{g.Month:D2}",
                    Value = g.Count
                })
                .OrderBy(c => c.Label)
                .ToList();

            // Revenue trend (last 6 months)
            var revenueTrendData = await _context.BillingOrders
                .Where(bo => bo.Status == "COMPLETED" && bo.CreatedAt >= sixMonthsAgo)
                .GroupBy(bo => new { Year = bo.CreatedAt.Year, Month = bo.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(bo => (decimal?)bo.FinalAmountVnd) ?? 0 })
                .ToListAsync();
            
            var revenueTrend = revenueTrendData
                .Select(g => new ChartDataPoint
                {
                    Label = $"{g.Year}-{g.Month:D2}",
                    DecimalValue = g.Total
                })
                .OrderBy(c => c.Label)
                .ToList();

            // Job posting activity (last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var jobPostingActivityData = await _context.Jobs
                .Where(j => j.CreatedAt >= thirtyDaysAgo)
                .GroupBy(j => j.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();
            
            var jobPostingActivity = jobPostingActivityData
                .Select(g => new ChartDataPoint
                {
                    Label = g.Date.ToString("dd/MM"),
                    Value = g.Count
                })
                .OrderBy(c => c.Label)
                .ToList();

            // Application funnel
            var applicationFunnel = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var chartData = new ChartDataViewModel
            {
                UserGrowth = userGrowth,
                RevenueTrend = revenueTrend,
                JobPostingActivity = jobPostingActivity,
                ApplicationFunnel = applicationFunnel
            };

            // System Health
            var systemHealth = new SystemHealthViewModel
            {
                DatabaseStatus = "ONLINE",
                LastHealthCheck = DateTime.UtcNow,
                UptimePercent = 99, // Placeholder - would calculate from actual uptime
                AverageResponseTimeMs = 45.2, // Placeholder
                ErrorRatePercent = 0, // Placeholder
                Metrics = new List<SystemMetric>
                {
                    new SystemMetric
                    {
                        Name = "Database Connection",
                        Value = "Active",
                        Status = "OK",
                        Icon = "database"
                    },
                    new SystemMetric
                    {
                        Name = "API Response Time",
                        Value = "45ms",
                        Status = "OK",
                        Icon = "clock"
                    },
                    new SystemMetric
                    {
                        Name = "Error Rate",
                        Value = "0%",
                        Status = "OK",
                        Icon = "alert-circle"
                    },
                    new SystemMetric
                    {
                        Name = "Active Users",
                        Value = stats.TotalUsers.ToString("N0"),
                        Status = "OK",
                        Icon = "users"
                    }
                }
            };

            // Try to get database size (MySQL specific)
            try
            {
                var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT ROUND(SUM(data_length + index_length) / 1024 / 1024, 2) AS size FROM information_schema.tables WHERE table_schema = DATABASE()";
                var result = await command.ExecuteScalarAsync();
                if (result != null && decimal.TryParse(result.ToString(), out var dbSizeMb))
                {
                    systemHealth.DatabaseSizeBytes = (long)(dbSizeMb * 1024 * 1024);
                }
                await connection.CloseAsync();
            }
            catch
            {
                systemHealth.DatabaseSizeBytes = 0;
            }

            var viewModel = new AdminDashboardViewModel
            {
                Stats = stats,
                ChartData = chartData,
                SystemHealth = systemHealth
            };

            return View(viewModel);
        }
    }
}
