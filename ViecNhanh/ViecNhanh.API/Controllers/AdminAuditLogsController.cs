using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Infrastructure.Persistence;
using System.Text.Json;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/audit-logs")]
public class AdminAuditLogsController : Controller
{
    private readonly AppDbContext _context;

    public AdminAuditLogsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? actionType, string? user, string? entityType, DateTime? from, DateTime? to, int page = 1, int pageSize = 50)
    {
        var query = _context.AuditLogs
            .Include(a => a.ActorUser)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(actionType))
        {
            query = query.Where(a => a.Action.Contains(actionType));
        }

        if (!string.IsNullOrEmpty(user))
        {
            var userFilter = user;
            query = query.Where(a => 
                (a.ActorUser != null && (a.ActorUser.Email != null && a.ActorUser.Email.Contains(userFilter) || a.ActorUser.Id.ToString().Contains(userFilter))) ||
                (a.ActorUserId != null && a.ActorUserId.ToString()!.Contains(userFilter)));
        }

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }

        if (from.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= to.Value.AddDays(1));
        }

        var totalRecords = await query.CountAsync();

        var logs = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new
            {
                Id = a.Id,
                Timestamp = a.CreatedAt,
                User = a.ActorUser != null ? a.ActorUser.Email : "System",
                UserId = a.ActorUserId,
                Action = a.Action,
                Entity = a.EntityType,
                EntityId = a.EntityId,
                Details = a.MetadataJson ?? "",
                IpAddress = a.Ip ?? "N/A",
                UserAgent = a.UserAgent
            })
            .ToListAsync();

        ViewBag.Logs = logs;
        ViewBag.ActionFilter = actionType;
        ViewBag.UserFilter = user;
        ViewBag.EntityTypeFilter = entityType;
        ViewBag.FromFilter = from;
        ViewBag.ToFilter = to;
        ViewBag.CurrentPage = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalRecords = totalRecords;
        ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        return View("~/Views/Admin/AuditLogs.cshtml");

    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(string? actionType, string? user, string? entityType, DateTime? from, DateTime? to)
    {
        var query = _context.AuditLogs
            .Include(a => a.ActorUser)
            .AsQueryable();

        // Apply same filters as Index
        if (!string.IsNullOrEmpty(actionType))
        {
            query = query.Where(a => a.Action.Contains(actionType));
        }

        if (!string.IsNullOrEmpty(user))
        {
            var userFilter = user;
            query = query.Where(a => 
                (a.ActorUser != null && (a.ActorUser.Email != null && a.ActorUser.Email.Contains(userFilter) || a.ActorUser.Id.ToString().Contains(userFilter))) ||
                (a.ActorUserId != null && a.ActorUserId.ToString()!.Contains(userFilter)));
        }

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }

        if (from.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= to.Value.AddDays(1));
        }

        var logs = await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(10000) // Limit export to 10k records
            .Select(a => new
            {
                Timestamp = a.CreatedAt,
                User = a.ActorUser != null ? a.ActorUser.Email : "System",
                Action = a.Action,
                Entity = a.EntityType,
                EntityId = a.EntityId,
                Details = a.MetadataJson ?? "",
                IpAddress = a.Ip ?? "N/A"
            })
            .ToListAsync();

        // Generate CSV
        var csv = new System.Text.StringBuilder();
        csv.AppendLine("Timestamp,User,Action,Entity,EntityId,Details,IpAddress");
        
        foreach (var log in logs)
        {
            csv.AppendLine($"{log.Timestamp:yyyy-MM-dd HH:mm:ss},\"{log.User}\",\"{log.Action}\",\"{log.Entity}\",{log.EntityId},\"{log.Details.Replace("\"", "\"\"")}\",\"{log.IpAddress}\"");
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
        var fileName = $"audit_logs_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
        
        return File(bytes, "text/csv", fileName);
    }
}
