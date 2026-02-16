using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Applications;
using ViecNhanh.API.ViewModels.Dashboard;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    [Route("Applications")]
    public class ApplicationsMvcController : Controller
    {
        private readonly AppDbContext _context;

        public ApplicationsMvcController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string? status = null)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var query = _context.Applications
                .Where(a => a.SeekerId == userId)
                .Include(a => a.Job)
                .ThenInclude(j => j.Employer)
                .AsQueryable();

            // Filter by status
            if (!string.IsNullOrEmpty(status) && status != "ALL")
            {
                query = query.Where(a => a.Status == status);
            }

            var applications = await query
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            // Get employer profiles
            var employerIds = applications.Select(a => a.Job.EmployerId).Distinct().ToList();
            var employerProfiles = await _context.EmployerProfiles
                .Where(ep => employerIds.Contains(ep.UserId))
                .ToDictionaryAsync(ep => ep.UserId);

            var applicationCards = applications.Select(a =>
            {
                var profile = employerProfiles.GetValueOrDefault(a.Job.EmployerId);
                return new ApplicationCardViewModel
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = a.Job.Title,
                    EmployerName = profile?.BusinessName ?? a.Job.Employer.DisplayName ?? "N/A",
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    TimeAgo = GetTimeAgo(a.AppliedAt)
                };
            }).ToList();

            // Get status counts
            var statusCounts = await _context.Applications
                .Where(a => a.SeekerId == userId)
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var viewModel = new MyApplicationsViewModel
            {
                CurrentStatus = status,
                Applications = applicationCards,
                StatusCounts = statusCounts,
                TotalCount = applicationCards.Count
            };

            return View("~/Views/Seeker/MyApplications.cshtml", viewModel);
        }

        [HttpPost("Cancel/{id}")]
        public async Task<IActionResult> Cancel(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var application = await _context.Applications
                .FirstOrDefaultAsync(a => a.Id == id && a.SeekerId == userId);

            if (application == null)
                return NotFound();

            if (application.Status != "PENDING")
            {
                TempData["ErrorMessage"] = "Chỉ có thể hủy ứng tuyển đang chờ duyệt";
                return RedirectToAction("Index");
            }

            application.Status = "CANCELLED";
            application.CancelledAt = DateTime.UtcNow;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã hủy ứng tuyển thành công";
            return RedirectToAction("Index");
        }

        [HttpPost("MarkCompleted/{id}")]
        public async Task<IActionResult> MarkCompleted(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var application = await _context.Applications
                .FirstOrDefaultAsync(a => a.Id == id && a.SeekerId == userId);

            if (application == null)
                return NotFound();

            if (application.Status != "ACCEPTED")
            {
                TempData["ErrorMessage"] = "Chỉ có thể đánh dấu hoàn thành cho ứng tuyển đã được chấp nhận";
                return RedirectToAction("Index");
            }

            application.Status = "COMPLETED";
            application.CompletedAt = DateTime.UtcNow;
            application.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã đánh dấu hoàn thành công việc";
            return RedirectToAction("Index", new { status = "COMPLETED" });
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var application = await _context.Applications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Employer)
                .Include(a => a.Job)
                    .ThenInclude(j => j.Category)
                .FirstOrDefaultAsync(a => a.Id == id && a.SeekerId == userId);

            if (application == null)
                return NotFound();

            // Get employer profile
            var employerProfile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == application.Job.EmployerId);

            // Get employer rating
            var trustScore = await _context.TrustScoreCaches
                .FirstOrDefaultAsync(ts => ts.UserId == application.Job.EmployerId);

            // Check if already reviewed
            var hasReviewed = await _context.Reviews
                .AnyAsync(r => r.ToUserId == application.Job.EmployerId && 
                              r.FromUserId == userId && 
                              r.JobId == application.JobId);

            // Build timeline
            var timeline = new List<TimelineItem>
            {
                new TimelineItem
                {
                    Status = "APPLIED",
                    Timestamp = application.AppliedAt,
                    Description = "Đã gửi ứng tuyển",
                    Icon = "bi-send",
                    ColorClass = "text-primary"
                }
            };

            if (application.Status == "ACCEPTED")
            {
                timeline.Add(new TimelineItem
                {
                    Status = "ACCEPTED",
                    Timestamp = application.UpdatedAt,
                    Description = "Nhà tuyển dụng đã chấp nhận",
                    Icon = "bi-check-circle",
                    ColorClass = "text-success"
                });
            }
            else if (application.Status == "REJECTED")
            {
                timeline.Add(new TimelineItem
                {
                    Status = "REJECTED",
                    Timestamp = application.UpdatedAt,
                    Description = "Đã bị từ chối",
                    Icon = "bi-x-circle",
                    ColorClass = "text-danger"
                });
            }
            else if (application.Status == "CANCELLED" && application.CancelledAt.HasValue)
            {
                timeline.Add(new TimelineItem
                {
                    Status = "CANCELLED",
                    Timestamp = application.CancelledAt.Value,
                    Description = "Bạn đã hủy ứng tuyển",
                    Icon = "bi-dash-circle",
                    ColorClass = "text-secondary"
                });
            }
            else if (application.Status == "COMPLETED" && application.CompletedAt.HasValue)
            {
                timeline.Add(new TimelineItem
                {
                    Status = "COMPLETED",
                    Timestamp = application.CompletedAt.Value,
                    Description = "Công việc đã hoàn thành",
                    Icon = "bi-check-circle-fill",
                    ColorClass = "text-primary"
                });
            }

            var viewModel = new ApplicationDetailViewModel
            {
                ApplicationId = application.Id,
                Status = application.Status,
                AppliedAt = application.AppliedAt,
                CancelledAt = application.CancelledAt,
                CompletedAt = application.CompletedAt,
                EmployerNote = application.EmployerNote,

                // Job info
                JobId = application.JobId,
                JobTitle = application.Job.Title,
                JobDescription = application.Job.Description,
                JobType = application.Job.JobType,
                SalaryMin = application.Job.SalaryMin,
                SalaryMax = application.Job.SalaryMax,
                SalaryDisplay = FormatSalary(application.Job.SalaryMin, application.Job.SalaryMax),
                AddressText = application.Job.AddressText ?? "N/A",
                IsFlashJob = application.Job.IsFlashJob,
                FlashDeadlineAt = application.Job.FlashDeadlineAt,

                // Employer info
                EmployerId = application.Job.EmployerId,
                EmployerName = employerProfile?.BusinessName ?? application.Job.Employer.DisplayName ?? "N/A",
                EmployerPhone = application.Status == "ACCEPTED" ? employerProfile?.BusinessPhone : null,
                EmployerEmail = application.Status == "ACCEPTED" ? employerProfile?.BusinessEmail : null,
                EmployerVerified = application.Job.EmployerVerified,
                EmployerRating = trustScore?.AverageRating,
                EmployerReviewCount = (int?)trustScore?.TotalReviews,

                // Timeline
                Timeline = timeline.OrderBy(t => t.Timestamp).ToList(),

                // Actions
                CanCancel = application.Status == "PENDING",
                CanComplete = application.Status == "ACCEPTED",
                CanReview = application.Status == "COMPLETED" && !hasReviewed,
                HasReviewed = hasReviewed
            };

            return View("~/Views/Seeker/ApplicationDetails.cshtml", viewModel);
        }

        private string FormatSalary(decimal? min, decimal? max)
        {
            if (!min.HasValue && !max.HasValue)
                return "Thỏa thuận";
            if (!min.HasValue)
                return $"Đến {max:N0} VND";
            if (!max.HasValue)
                return $"Từ {min:N0} VND";
            return $"{min:N0} - {max:N0} VND";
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
