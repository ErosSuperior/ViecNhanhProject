using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.ViewComponents
{
    public class NavigationViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public NavigationViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new NavigationViewModel
            {
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            };

            if (model.IsAuthenticated)
            {
                var claimsPrincipal = User as ClaimsPrincipal;
                if (claimsPrincipal != null)
                {
                    var userIdClaim = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!string.IsNullOrEmpty(userIdClaim) && ulong.TryParse(userIdClaim, out var userId))
                    {
                        model.UserId = userId;
                        model.UserName = User.Identity?.Name ?? "User";

                        // Fetch unread notification count
                        model.UnreadNotificationCount = await _context.Notifications
                            .CountAsync(n => n.UserId == userId && !n.IsRead);

                        // Get user role
                        var roleClaim = claimsPrincipal.FindFirstValue(ClaimTypes.Role);
                        model.UserRole = roleClaim ?? "JOB_SEEKER";

                        // Fetch user profile for avatar
                        var user = await _context.Users
                            .FirstOrDefaultAsync(u => u.Id == userId);
                        
                        if (user != null)
                        {
                            model.UserAvatar = user.AvatarUrl;
                        }
                    }
                }
            }

            return View(model);
        }
    }

    public class NavigationViewModel
    {
        public bool IsAuthenticated { get; set; }
        public ulong UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = "JOB_SEEKER";
        public int UnreadNotificationCount { get; set; }
        public string? UserAvatar { get; set; }
    }
}
