using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/audit-logs")]
public class AdminAuditLogsController : Controller
{
    [HttpGet]
    public IActionResult Index(string? action, string? user, DateTime? from, DateTime? to)
    {
        // Demo audit logs - in production this would query a real audit log table
        var logs = new List<dynamic>
        {
            new { Id = 1, Timestamp = DateTime.UtcNow.AddHours(-2), User = "admin@viecnhanh.vn", Action = "USER_SUSPENDED", Entity = "User", EntityId = "12345", Details = "Suspended user for policy violation", IpAddress = "192.168.1.1" },
            new { Id = 2, Timestamp = DateTime.UtcNow.AddHours(-5), User = "admin@viecnhanh.vn", Action = "JOB_BLOCKED", Entity = "Job", EntityId = "67890", Details = "Blocked job for inappropriate content", IpAddress = "192.168.1.1" },
            new { Id = 3, Timestamp = DateTime.UtcNow.AddDays(-1), User = "admin@viecnhanh.vn", Action = "COUPON_CREATED", Entity = "Coupon", EntityId = "SUMMER2024", Details = "Created 20% discount coupon", IpAddress = "192.168.1.2" },
            new { Id = 4, Timestamp = DateTime.UtcNow.AddDays(-2), User = "staff@viecnhanh.vn", Action = "VERIFICATION_APPROVED", Entity = "IdentityVerification", EntityId = "44556", Details = "Approved identity verification", IpAddress = "10.0.0.5" },
            new { Id = 5, Timestamp = DateTime.UtcNow.AddDays(-3), User = "admin@viecnhanh.vn", Action = "PLAN_UPDATED", Entity = "Plan", EntityId = "PRO", Details = "Updated PRO plan pricing", IpAddress = "192.168.1.1" },
        };

        ViewBag.Logs = logs;
        ViewBag.ActionFilter = action;
        ViewBag.UserFilter = user;
        
        return View("Admin/AuditLogs");
    }
}
