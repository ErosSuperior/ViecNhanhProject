using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.ViewComponents
{
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public NotificationBellViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!(User.Identity?.IsAuthenticated ?? false))
                return Content(string.Empty);

            var claimsPrincipal = User as ClaimsPrincipal;
            if (claimsPrincipal == null)
                return Content(string.Empty);

            var userIdClaim = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                return Content(string.Empty);

            var userId = ulong.Parse(userIdClaim);

            var unreadCount = await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);

            return View(unreadCount);
        }
    }
}
