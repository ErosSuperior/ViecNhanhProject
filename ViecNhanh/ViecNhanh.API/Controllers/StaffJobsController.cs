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
    [Route("staff/jobs")]
    public class StaffJobsController : Controller
    {
        private readonly AppDbContext _context;

        public StaffJobsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> JobModerations()
        {
            var pending = await _context.Jobs
                .Where(j => j.ModerationStatus == "UNDER_REVIEW")
                .Include(j => j.Employer)
                .ThenInclude(e => e.EmployerProfileUser)
                .OrderBy(j => j.CreatedAt) // Oldest first
                .ToListAsync();

            var items = pending.Select(j =>
            {
                var employerProfile = j.Employer.EmployerProfileUser;
                return new JobModerationItemViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    EmployerName = employerProfile?.BusinessName ?? j.Employer.DisplayName ?? j.Employer.Email,
                    EmployerEmail = j.Employer.Email,
                    CreatedAt = j.CreatedAt,
                    WaitTime = GetWaitTime(j.CreatedAt)
                };
            }).ToList();

            var viewModel = new JobModerationQueueViewModel
            {
                PendingJobs = items
            };

            return View("~/Views/Staff/JobModerations.cshtml", viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> JobModerationDetail(ulong id)
        {
            var job = await _context.Jobs
                .Include(j => j.Employer)
                .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.JobMedia)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                return NotFound();

            var employerProfile = job.Employer.EmployerProfileUser;

            var viewModel = new JobModerationDetailViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                JobType = job.JobType,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                AddressText = job.AddressText,
                EmployerId = job.EmployerId,
                EmployerName = employerProfile?.BusinessName ?? job.Employer.DisplayName ?? job.Employer.Email,
                EmployerEmail = job.Employer.Email,
                EmployerVerified = employerProfile?.VerificationStatus == "APPROVED",
                CreatedAt = job.CreatedAt,
                Media = job.JobMedia.Select(m => new JobMediumViewModel
                {
                    Id = m.Id,
                    MediaType = m.MediaType,
                    Url = m.Url
                }).ToList()
            };

            return View("~/Views/Staff/JobModerationDetail.cshtml", viewModel);
        }

        [HttpPost("{id}/Approve")]
        public async Task<IActionResult> ApproveJob(ulong id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            job.ModerationStatus = "NORMAL";
            job.Status = "OPEN";
            job.UpdatedAt = DateTime.UtcNow;

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã phê duyệt việc làm thành công";
            return RedirectToAction("JobModerations");
        }

        [HttpPost("{id}/Reject")]
        public async Task<IActionResult> RejectJob(ulong id, [FromForm] string reason)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            job.ModerationStatus = "REMOVED";
            job.Status = "CLOSED";
            job.UpdatedAt = DateTime.UtcNow;

            // TODO: Store rejection reason

            // TODO: Create audit log

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã từ chối việc làm";
            return RedirectToAction("JobModerations");
        }

        private string GetWaitTime(DateTime createdAt)
        {
            var timeSpan = DateTime.UtcNow - createdAt;
            if (timeSpan.TotalDays >= 1)
                return $"{(int)timeSpan.TotalDays} ngày";
            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours} giờ";
            return $"{(int)timeSpan.TotalMinutes} phút";
        }
    }
}
