using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Notifications;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 20, bool? unreadOnly = null)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var query = _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .AsQueryable();

            if (unreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }

            var totalCount = await query.CountAsync();
            var unreadCount = await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);

            var notifications = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var notificationItems = notifications.Select(n => new NotificationItemViewModel
            {
                Id = n.Id,
                Title = n.Title,
                Body = n.Body,
                NotificationType = n.Type,
                ActionUrl = ExtractActionUrl(n.PayloadJson), // Extract from payload
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                TimeAgo = GetTimeAgo(n.CreatedAt),
                IconClass = GetIconClass(n.Type)
            }).ToList();

            var viewModel = new NotificationsViewModel
            {
                Notifications = notificationItems,
                UnreadCount = unreadCount,
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return View("~/Views/Notifications/NotificationList.cshtml", viewModel);
        }

        [HttpGet("GetLatest")]
        public async Task<IActionResult> GetLatest(int count = 5)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(count)
                .ToListAsync();

            var items = notifications.Select(n => new NotificationItemViewModel
            {
                Id = n.Id,
                Title = n.Title,
                Body = n.Body,
                NotificationType = n.Type,
                ActionUrl = ExtractActionUrl(n.PayloadJson), // Extract from payload
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                TimeAgo = GetTimeAgo(n.CreatedAt),
                IconClass = GetIconClass(n.Type)
            }).ToList();

            return PartialView("_NotificationList", items);
        }

        [HttpGet("UnreadCount")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var count = await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);

            return Json(new { count });
        }

        [HttpPost("{id}/MarkAsRead")]
        public async Task<IActionResult> MarkAsRead(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (notification == null)
                return NotFound();

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost("MarkAllAsRead")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var unreadNotifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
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

        private string GetIconClass(string notificationType)
        {
            return notificationType switch
            {
                "APPLICATION_ACCEPTED" => "bi-check-circle-fill text-success",
                "APPLICATION_REJECTED" => "bi-x-circle-fill text-danger",
                "JOB_POSTED" => "bi-briefcase-fill text-primary",
                "FLASH_JOB" => "bi-lightning-fill text-warning",
                "VERIFICATION_APPROVED" => "bi-patch-check-fill text-success",
                "VERIFICATION_REJECTED" => "bi-exclamation-triangle-fill text-danger",
                "REVIEW_RECEIVED" => "bi-star-fill text-warning",
                "PAYMENT_SUCCESS" => "bi-currency-exchange text-success",
                _ => "bi-bell-fill text-primary"
            };
        }

        private string? ExtractActionUrl(string? payloadJson)
        {
            if (string.IsNullOrEmpty(payloadJson))
                return null;

            try
            {
                var payload = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(payloadJson);
                if (payload != null && payload.TryGetValue("actionUrl", out var actionUrl))
                {
                    return actionUrl?.ToString();
                }
            }
            catch
            {
                // Ignore JSON parsing errors
            }

            return null;
        }

        [HttpGet("Settings")]
        [Authorize]
        public IActionResult Settings()
        {
            // TODO: Load user's notification preferences from database
            // For now, return default settings
            var viewModel = new NotificationSettingsViewModel();
            return View(viewModel);
        }

        [HttpPost("Settings")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(NotificationSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // TODO: Save notification preferences to database
            // For now, just show success message
            TempData["SuccessMessage"] = "Đã cập nhật cài đặt thông báo thành công!";
            return RedirectToAction("Settings");
        }
    }
}
