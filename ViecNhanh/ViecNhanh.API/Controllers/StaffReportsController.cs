using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Staff;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "STAFF,ADMIN")]
    [Route("staff/reports")]
    public class StaffReportsController : Controller
    {
        private readonly AppDbContext _context;

        public StaffReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Reports(string? status = null)
        {
            var query = _context.Reports
                .Include(r => r.Reporter)
                .Include(r => r.ReportEvidences)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "ALL")
            {
                query = query.Where(r => r.Status == status);
            }

            var reports = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // Load target objects for preview
            var reportItems = new List<ReportItemViewModel>();
            foreach (var report in reports)
            {
                string targetPreview = "N/A";
                
                if (report.TargetType == "USER")
                {
                    var user = await _context.Users.FindAsync(report.TargetId);
                    targetPreview = user?.DisplayName ?? user?.Email ?? "N/A";
                }
                else if (report.TargetType == "JOB")
                {
                    var job = await _context.Jobs.FindAsync(report.TargetId);
                    targetPreview = job?.Title ?? "N/A";
                }
                else if (report.TargetType == "APPLICATION")
                {
                    targetPreview = $"Application #{report.TargetId}";
                }
                else if (report.TargetType == "REVIEW")
                {
                    targetPreview = $"Review #{report.TargetId}";
                }

                reportItems.Add(new ReportItemViewModel
                {
                    Id = report.Id,
                    ReportType = report.Category,
                    TargetType = report.TargetType,
                    TargetId = report.TargetId,
                    TargetPreview = targetPreview,
                    ReporterName = report.Reporter.DisplayName ?? report.Reporter.Email,
                    ReporterEmail = report.Reporter.Email,
                    Reason = report.Category,
                    Description = report.Description,
                    Status = report.Status,
                    Priority = "MEDIUM", // Report entity doesn't have Priority field
                    CreatedAt = report.CreatedAt,
                    EvidenceCount = report.ReportEvidences.Count
                });
            }

            var statusCounts = await _context.Reports
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var viewModel = new ReportsQueueViewModel
            {
                CurrentStatus = status,
                Reports = reportItems,
                StatusCounts = statusCounts
            };

            return View("~/Views/Staff/Reports.cshtml", viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ReportDetail(ulong id)
        {
            var report = await _context.Reports
                .Include(r => r.Reporter)
                .Include(r => r.ReportEvidences)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null)
                return NotFound();

            string targetPreview = "N/A";
            
            if (report.TargetType == "USER")
            {
                var user = await _context.Users.FindAsync(report.TargetId);
                targetPreview = user?.DisplayName ?? user?.Email ?? "N/A";
            }
            else if (report.TargetType == "JOB")
            {
                var job = await _context.Jobs.FindAsync(report.TargetId);
                targetPreview = job?.Title ?? "N/A";
            }
            else if (report.TargetType == "APPLICATION")
            {
                targetPreview = $"Application #{report.TargetId}";
            }
            else if (report.TargetType == "REVIEW")
            {
                targetPreview = $"Review #{report.TargetId}";
            }

            var viewModel = new ReportDetailViewModel
            {
                Id = report.Id,
                ReportType = report.Category,
                TargetType = report.TargetType,
                TargetId = report.TargetId,
                TargetPreview = targetPreview,
                ReporterId = report.ReporterId,
                ReporterName = report.Reporter.DisplayName ?? report.Reporter.Email,
                ReporterEmail = report.Reporter.Email,
                Reason = report.Category,
                Description = report.Description,
                Status = report.Status,
                Priority = "MEDIUM", // Report entity doesn't have Priority field
                CreatedAt = report.CreatedAt,
                Evidences = report.ReportEvidences.Select(e => new ReportEvidenceViewModel
                {
                    Id = e.Id,
                    EvidenceType = "IMAGE", // ReportEvidence doesn't have EvidenceType, default to IMAGE
                    FileUrl = e.Url,
                    Note = e.Note,
                    CreatedAt = e.CreatedAt
                }).ToList()
            };

            return View("~/Views/Staff/ReportDetail.cshtml", viewModel);
        }

        [HttpPost("{id}/Resolve")]
        public async Task<IActionResult> ResolveReport(ulong id, [FromForm] string? resolutionNote)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var report = await _context.Reports.FindAsync(id);
            if (report == null)
                return NotFound();

            report.Status = "RESOLVED";
            report.ResolvedAt = DateTime.UtcNow;
            report.ResolvedBy = userId;
            report.ResolutionNote = resolutionNote;

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã xử lý báo cáo thành công";
            return RedirectToAction("Reports");
        }

        [HttpPost("{id}/Reject")]
        public async Task<IActionResult> RejectReport(ulong id, [FromForm] string? reason)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var report = await _context.Reports.FindAsync(id);
            if (report == null)
                return NotFound();

            report.Status = "REJECTED";
            report.ResolvedAt = DateTime.UtcNow;
            report.ResolvedBy = userId;
            report.ResolutionNote = reason;

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã từ chối báo cáo";
            return RedirectToAction("Reports");
        }
    }
}
