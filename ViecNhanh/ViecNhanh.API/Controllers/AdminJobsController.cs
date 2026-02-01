using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Admin;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/jobs")]
public class AdminJobsController : Controller
{
    private readonly AppDbContext _context;

    public AdminJobsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? status,
        string? moderationStatus,
        int page = 1,
        int pageSize = 20)
    {
        var query = _context.Jobs
            .Include(j => j.Employer)
            .AsQueryable();

        // Search filter
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(j =>
                j.Title.Contains(search) ||
                j.Description.Contains(search));
        }

        // Status filter
        if (!string.IsNullOrEmpty(status) && status != "ALL")
        {
            query = query.Where(j => j.Status == status);
        }

        // Moderation status filter
        if (!string.IsNullOrEmpty(moderationStatus))
        {
            if (moderationStatus == "FLAGGED")
            {
                // TODO: Add flagged field to Job entity
                // query = query.Where(j => j.IsFlagged);
            }
        }

        var totalRecords = await _context.Jobs.CountAsync();
        var filteredRecords = await query.CountAsync();

        var jobs = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new JobListItem
            {
                JobId = j.Id,
                Title = j.Title,
                Type = j.JobType,
                Status = j.Status,
                IsFlash = j.IsFlashJob,
                Salary = j.SalaryMin ?? 0,
                City = j.AddressText ?? "",
                District = "",
                EmployerId = j.EmployerId,
                EmployerName = j.Employer.DisplayName ?? j.Employer.Email,
                EmployerVerified = j.Employer.VerifiedBadge,
                ViewCount = 0, // TODO: Count from JobViewLog
                ApplicationCount = j.Applications.Count,
                CreatedAt = j.CreatedAt,
                ExpiresAt = j.ExpiresAt
            })
            .ToListAsync();

        var viewModel = new AdminJobsViewModel
        {
            Jobs = jobs,
            TotalRecords = totalRecords,
            FilteredRecords = filteredRecords,
            CurrentPage = page,
            PageSize = pageSize,
            SearchQuery = search,
            Status = status,
            ModerationStatus = moderationStatus
        };

        return View("~/Views/Admin/JobManagement.cshtml", viewModel);
    }

    [HttpPost("{id}/block")]
    public async Task<IActionResult> BlockJob(ulong id, [FromForm] string reason)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return NotFound();

        job.Status = "CLOSED";
        job.UpdatedAt = DateTime.UtcNow;
        // TODO: Add BlockReason field

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã chặn tin tuyển dụng";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/unblock")]
    public async Task<IActionResult> UnblockJob(ulong id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return NotFound();

        job.ModerationStatus = "NORMAL";
        job.Status = "OPEN";
        job.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        job.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã mở khóa tin tuyển dụng";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/flag")]
    public async Task<IActionResult> FlagJob(ulong id, [FromForm] string reason)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return NotFound();

        // TODO: Add IsFlagged and FlagReason fields to Job entity

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã đánh dấu tin tuyển dụng nghi ngờ";
        return RedirectToAction(nameof(Index));
    }

    //[HttpGet("{id}/moderate")]
    //public async Task<IActionResult> Moderate(ulong id)
    //{
    //    var job = await _context.Jobs
    //        .Include(j => j.Employer)
    //        .Include(j => j.Category)
    //        .Include(j => j.JobRequiredSkills)
    //        .ThenInclude(rs => rs.Skill)
    //        .Include(j => j.JobMedia)
    //        .FirstOrDefaultAsync(j => j.Id == id);

    //    if (job == null)
    //        return NotFound();

    //    // Get reports for this job
    //    var reports = await _context.Reports
    //        .Include(r => r.Reporter)
    //        .Where(r => r.TargetType == "JOB" && r.TargetId == id)
    //        .OrderByDescending(r => r.CreatedAt)
    //        .ToListAsync();

    //    ViewBag.Job = job;
    //    ViewBag.Reports = reports;
    //    ViewBag.ModerationStatuses = new[] { "NORMAL", "FLAGGED", "REVIEWED", "APPROVED", "REJECTED" };

    //    return View("~/Views/Admin/JobModeration.cshtml");
    //}
    [HttpGet("{id}/moderate")]
    public async Task<IActionResult> Moderate(ulong id)
    {
        var job = await _context.Jobs
            .AsNoTracking()
            .Include(j => j.Employer)
            .Include(j => j.Category)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (job == null)
            return NotFound();

        var skills = await _context.JobRequiredSkills
            .AsNoTracking()
            .Where(x => x.JobId == id)
            .Include(x => x.Skill)
            .ToListAsync();

        var media = await _context.JobMedia
            .AsNoTracking()
            .Where(x => x.JobId == id)
            .ToListAsync();

        var reports = await _context.Reports
            .AsNoTracking()
            .Include(r => r.Reporter)
            .Where(r => r.TargetType == "JOB" && r.TargetId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.Job = job;
        ViewBag.JobRequiredSkills = skills;
        ViewBag.JobMedia = media;
        ViewBag.Reports = reports;
        ViewBag.ModerationStatuses = new[]
        {
        "NORMAL", "FLAGGED", "REVIEWED", "APPROVED", "REJECTED"
    };

        return View("~/Views/Admin/JobModeration.cshtml");
    }

    [HttpPost("{id}/moderate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ModerateJob(ulong id, [FromForm] string moderationStatus, [FromForm] string? moderationNote)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return NotFound();

        job.ModerationStatus = moderationStatus;
        job.UpdatedAt = DateTime.UtcNow;

        // If approved and was flagged, change status to OPEN
        if (moderationStatus == "APPROVED" && job.Status != "OPEN")
        {
            job.Status = "OPEN";
        }

        // Create audit log
        var currentUserId = ulong.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var auditLog = new ViecNhanh.Domain.Entities.AuditLog
        {
            ActorUserId = currentUserId,
            ActorRole = "ADMIN",
            Action = $"JOB_MODERATED_{moderationStatus}",
            EntityType = "JOB",
            EntityId = id,
            Ip = HttpContext.Connection.RemoteIpAddress?.ToString(),
            MetadataJson = System.Text.Json.JsonSerializer.Serialize(new { Note = moderationNote }),
            CreatedAt = DateTime.UtcNow
        };
        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật trạng thái kiểm duyệt: {moderationStatus}";
        return RedirectToAction(nameof(Moderate), new { id });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(ulong id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
            return NotFound();

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa tin tuyển dụng vĩnh viễn";
        return Json(new { success = true });
    }
}
