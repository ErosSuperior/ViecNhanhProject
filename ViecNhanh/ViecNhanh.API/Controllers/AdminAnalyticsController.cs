using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Admin;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/analytics")]
public class AdminAnalyticsController : Controller
{
    private readonly AppDbContext _context;

    public AdminAnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Get real data for analytics
        var totalUsers = await _context.Users.CountAsync();
        var totalJobs = await _context.Jobs.CountAsync();
        var totalApplications = await _context.Applications.CountAsync();
        var totalRevenue = await _context.BillingOrders
            .Where(bo => bo.Status == "COMPLETED")
            .SumAsync(bo => (decimal?)bo.FinalAmountVnd) ?? 0;

        // Revenue by plan (last 30 days)
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var revenueByPlan = await _context.BillingOrders
            .Include(bo => bo.Plan)
            .Where(bo => bo.Status == "COMPLETED" && bo.CreatedAt >= thirtyDaysAgo)
            .GroupBy(bo => bo.Plan != null ? bo.Plan.Name : "Unknown")
            .Select(g => new { PlanName = g.Key, Revenue = g.Sum(bo => (decimal?)bo.FinalAmountVnd) ?? 0 })
            .ToListAsync();

        // User growth (last 6 months)
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
        var userGrowthData = await _context.Users
            .Where(u => u.CreatedAt >= sixMonthsAgo)
            .GroupBy(u => new { Year = u.CreatedAt.Year, Month = u.CreatedAt.Month })
            .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
            .ToListAsync();
        
        var userGrowth = userGrowthData
            .Select(g => new { Label = $"{g.Year}-{g.Month:D2}", Count = g.Count })
            .OrderBy(x => x.Label)
            .ToList();

        // Daily active users (last 7 days)
        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
        var dailyActiveUsers = await _context.Users
            .Where(u => u.LastLoginAt.HasValue && u.LastLoginAt.Value >= sevenDaysAgo)
            .GroupBy(u => u.LastLoginAt!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync();

        // Application status distribution
        var applicationStatus = await _context.Applications
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // Top job categories
        var topJobCategories = await _context.Jobs
            .Where(j => j.Status == "ACTIVE")
            .Include(j => j.Category)
            .GroupBy(j => j.Category != null ? j.Category.Name : "Unknown")
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        // Active jobs (currently open)
        var activeJobs = await _context.Jobs.CountAsync(j => j.Status == "ACTIVE");

        // User by role distribution
        var usersByRole = await _context.Users
            .GroupBy(u => u.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToListAsync();

        // Job status distribution
        var jobsByStatus = await _context.Jobs
            .GroupBy(j => j.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalJobs = totalJobs;
        ViewBag.ActiveJobs = activeJobs;
        ViewBag.TotalApplications = totalApplications;
        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.RevenueByPlan = revenueByPlan;
        ViewBag.UserGrowth = userGrowth;
        ViewBag.DailyActiveUsers = dailyActiveUsers;
        ViewBag.ApplicationStatus = applicationStatus;
        ViewBag.TopJobCategories = topJobCategories;
        ViewBag.UsersByRole = usersByRole;
        ViewBag.JobsByStatus = jobsByStatus;

        return View("~/Views/Admin/DeepAnalytics.cshtml");
    }
}
