using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services
{
    public class PushNotificationService : IPushNotificationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PushNotificationService> _logger;
        private readonly AppDbContext _context;

        public PushNotificationService(IConfiguration configuration, ILogger<PushNotificationService> logger, AppDbContext context)
        {
            _configuration = configuration;
            _logger = logger;
            _context = context;
        }

        public async Task SendPushNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null)
        {
            // TODO: Integrate with Firebase Cloud Messaging
            _logger.LogInformation($"Push notification sent to {deviceToken}: {title}");
            await Task.CompletedTask;
        }

        public async Task SendPushNotificationToUserAsync(ulong userId, string title, string body, Dictionary<string, string>? data = null)
        {
            var deviceTokens = await _context.DeviceTokens
                .Where(dt => dt.UserId == userId && dt.IsActive == true)
                .Select(dt => dt.Token)
                .ToListAsync();

            foreach (var token in deviceTokens)
            {
                await SendPushNotificationAsync(token, title, body, data);
            }
        }

        public async Task SendPushNotificationToMultipleAsync(List<string> deviceTokens, string title, string body, Dictionary<string, string>? data = null)
        {
            foreach (var token in deviceTokens)
            {
                await SendPushNotificationAsync(token, title, body, data);
            }
        }
    }
}
