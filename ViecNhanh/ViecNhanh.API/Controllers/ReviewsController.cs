using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Reviews;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ITrustScoreService _trustScoreService;

        public ReviewsController(AppDbContext context, ITrustScoreService trustScoreService)
        {
            _context = context;
            _trustScoreService = trustScoreService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ulong? userId = null)
        {
            var query = _context.Reviews
                .Include(r => r.FromUser)
                .Include(r => r.Job)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(r => r.ToUserId == userId.Value);
            }
            else if (User.Identity?.IsAuthenticated == true)
            {
                var currentUserId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                query = query.Where(r => r.ToUserId == currentUserId);
            }

            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var reviewItems = reviews.Select(r => new ReviewItemViewModel
            {
                Id = r.Id,
                ReviewerId = r.FromUserId,
                ReviewerName = r.FromUser.DisplayName ?? r.FromUser.Email,
                ReviewerAvatar = r.FromUser.AvatarUrl,
                ReviewerVerified = r.FromUser.VerifiedBadge,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                TimeAgo = GetTimeAgo(r.CreatedAt),
                JobId = r.JobId,
                JobTitle = r.Job.Title
            }).ToList();

            var targetUserId = userId ?? (User.Identity?.IsAuthenticated == true 
                ? ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) 
                : (ulong?)null);

            var averageRating = reviews.Any() 
                ? (decimal?)reviews.Average(r => r.Rating) 
                : null;

            var ratingDistribution = reviews
                .GroupBy(r => r.Rating)
                .ToDictionary(g => (int)g.Key, g => g.Count());

            var viewModel = new ReviewsViewModel
            {
                Reviews = reviewItems,
                TotalCount = reviewItems.Count,
                AverageRating = averageRating,
                RatingDistribution = ratingDistribution
            };

            return View("Reviews/ReviewList", viewModel);
        }

        [HttpGet("Create/{applicationId}")]
        [Authorize]
        public async Task<IActionResult> Create(ulong applicationId)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = await _context.Applications
                .Include(a => a.Job)
                .ThenInclude(j => j.Employer)
                .FirstOrDefaultAsync(a => a.Id == applicationId && a.SeekerId == userId);

            if (application == null)
                return NotFound();

            if (application.Status != "COMPLETED")
            {
                TempData["ErrorMessage"] = "Chỉ có thể đánh giá sau khi hoàn thành công việc";
                return RedirectToAction("Index", "Applications");
            }

            // Check if review already exists
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.JobId == application.JobId && 
                                         r.FromUserId == userId && 
                                         r.ToUserId == application.Job.EmployerId);

            if (existingReview != null)
            {
                TempData["ErrorMessage"] = "Bạn đã đánh giá cho công việc này rồi";
                return RedirectToAction("Index", "Applications");
            }

            var viewModel = new CreateReviewViewModel
            {
                ApplicationId = applicationId,
                ToUserId = application.Job.EmployerId,
                ToUserName = application.Job.Employer.DisplayName ?? application.Job.Employer.Email,
                JobId = application.JobId,
                JobTitle = application.Job.Title
            };

            return View(viewModel);
        }

        [HttpPost("Create")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.Id == model.ApplicationId && a.SeekerId == userId);

            if (application == null)
                return NotFound();

            // Check if review already exists
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.JobId == application.JobId && 
                                         r.FromUserId == userId && 
                                         r.ToUserId == model.ToUserId);

            if (existingReview != null)
            {
                ModelState.AddModelError(string.Empty, "Bạn đã đánh giá cho công việc này rồi");
                return View(model);
            }

            var review = new Review
            {
                JobId = application.JobId,
                FromUserId = userId,
                ToUserId = model.ToUserId,
                Rating = (byte)model.Rating,
                Comment = model.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Update trust score for the reviewed user in background
            BackgroundJob.Enqueue(() => _trustScoreService.UpdateTrustScoreAsync(model.ToUserId));

            TempData["SuccessMessage"] = "Đã gửi đánh giá thành công!";
            return RedirectToAction("Index", "Applications");
        }

        [HttpGet("MyReviews")]
        [Authorize]
        public async Task<IActionResult> MyReviews()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await Index(userId);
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
