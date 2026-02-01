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
        var userGrowth = await _context.Users
            .Where(u => u.CreatedAt >= sixMonthsAgo)
            .GroupBy(u => new { Year = u.CreatedAt.Year, Month = u.CreatedAt.Month })
            .Select(g => new { Label = $"{g.Key.Year}-{g.Key.Month:D2}", Count = g.Count() })
            .OrderBy(x => x.Label)
            .ToListAsync();

        // Daily active users (last 7 days)
        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
        var dailyActiveUsers = await _context.Users
            .Where(u => u.LastLoginAt >= sevenDaysAgo)
            .GroupBy(u => u.LastLoginAt.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync();

        // Application status distribution
        var applicationStatus = await _context.Applications
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalJobs = totalJobs;
        ViewBag.TotalApplications = totalApplications;
        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.RevenueByPlan = revenueByPlan;
        ViewBag.UserGrowth = userGrowth;
        ViewBag.DailyActiveUsers = dailyActiveUsers;
        ViewBag.ApplicationStatus = applicationStatus;

        return View("~/Views/Admin/DeepAnalytics.cshtml");
    }
}
