using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Geometries;
using ViecNhanh.Application.Common.Models;
using ViecNhanh.Application.Interfaces;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

/// <summary>
/// Service for handling Flash Job notifications to nearby seekers
/// </summary>
public class FlashJobNotificationService
{
    private readonly AppDbContext _context;
    private readonly IPushNotificationService _pushService;
    private readonly INotificationTemplateRenderer _templateRenderer;
    private readonly ILogger<FlashJobNotificationService> _logger;

    public FlashJobNotificationService(
        AppDbContext context,
        IPushNotificationService pushService,
        INotificationTemplateRenderer templateRenderer,
        ILogger<FlashJobNotificationService> logger)
    {
        _context = context;
        _pushService = pushService;
        _templateRenderer = templateRenderer;
        _logger = logger;
    }

    /// <summary>
    /// Sends push notifications to seekers within radius of flash job
    /// </summary>
    /// <param name="jobId">The flash job ID</param>
    /// <param name="radiusKm">Search radius in kilometers (default 5km) - currently not implemented</param>
    public async Task SendFlashJobNotificationsAsync(ulong jobId, double radiusKm = 5.0)
    {
        try
        {
            // Get flash job details
            var job = await _context.Jobs
                .Include(j => j.Category)
                .Include(j => j.Employer)
                .FirstOrDefaultAsync(j => j.Id == jobId && j.IsFlashJob == true);

            if (job == null)
            {
                _logger.LogWarning($"Flash job {jobId} not found or not a flash job");
                return;
            }

            // TODO: Implement location-based filtering when JobLocation table is ready
            // For now, send to all active seekers (limit to prevent spam)
            var activeSeekersCount = await _context.Users
                .Where(u => u.Role == "SEEKER" && u.Status == "ACTIVE")
                .CountAsync();

            _logger.LogInformation($"Flash job {jobId} created. Would notify {activeSeekersCount} seekers when location filter implemented");

            // Prepare notification variables
            var employerName = job.Employer.Role == "EMPLOYER" ? "Nhà tuyển dụng" : "Người dùng";
            var salary = job.SalaryMin.HasValue ? $"{job.SalaryMin:N0}đ" : "Thỏa thuận";
            
            var variables = new Dictionary<string, string>
            {
                { "job_title", job.Title },
                { "employer_name", employerName },
                { "salary", salary },
                { "category", job.Category?.Name ?? "Chưa phân loại" },
                { "distance", "gần bạn" }
            };

            var rendered = await _templateRenderer.RenderAsync("FLASH_JOB_NEARBY", variables);
            
            if (rendered == null)
            {
                _logger.LogWarning("FLASH_JOB_NEARBY template not found, using default");
                rendered = new RenderedNotification
                {
                    Title = $"⚡ Việc gấp: {job.Title}",
                    Body = $"{employerName} đang cần tuyển gấp!",
                    Type = "FLASH_JOB",
                    Channels = "PUSH"
                };
            }

            // For development: Log instead of sending to prevent spam
            _logger.LogInformation($"Flash job notification ready: {rendered.Title} - {rendered.Body}");
            
            // TODO: Uncomment when ready for production with location filtering
            /*
            var nearbyUsers = await _context.Users
                .Where(u => u.Role == "SEEKER" && u.IsActive == true)
                .Take(50) // Limit to prevent overwhelming system
                .Select(u => new { u.Id, u.FirstName })
                .ToListAsync();

            foreach (var user in nearbyUsers)
            {
                try
                {
                    var notification = new Domain.Entities.Notification
                    {
                        UserId = user.Id,
                        Type = rendered.Type,
                        Title = rendered.Title,
                        Body = rendered.Body,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Notifications.Add(notification);
                    await _context.SaveChangesAsync();

                    if (rendered.Channels.Contains("PUSH"))
                    {
                        var pushData = new Dictionary<string, string>
                        {
                            { "type", "FLASH_JOB" },
                            { "job_id", jobId.ToString() },
                            { "notification_id", notification.Id.ToString() }
                        };

                        await _pushService.SendPushNotificationToUserAsync(
                            user.Id, 
                            rendered.Title, 
                            rendered.Body, 
                            pushData);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send notification to user {user.Id} for flash job {jobId}");
                }
            }
            */
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error sending flash job notifications for job {jobId}");
            throw;
        }
    }
}
