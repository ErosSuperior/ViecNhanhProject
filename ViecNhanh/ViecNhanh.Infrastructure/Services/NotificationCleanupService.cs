using Microsoft.EntityFrameworkCore;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

public interface INotificationCleanupService
{
    Task CleanupOldNotificationsAsync();
}

public class NotificationCleanupService : INotificationCleanupService
{
    private readonly AppDbContext _context;

    public NotificationCleanupService(AppDbContext context)
    {
        _context = context;
    }

    public async Task CleanupOldNotificationsAsync()
    {
        // Delete read notifications older than 30 days
        var cutoffDate = DateTime.UtcNow.AddDays(-30);

        var oldNotifications = await _context.Notifications
            .Where(n => n.IsRead && n.CreatedAt < cutoffDate)
            .ToListAsync();

        if (oldNotifications.Any())
        {
            _context.Notifications.RemoveRange(oldNotifications);
            await _context.SaveChangesAsync();
        }
    }
}
