using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IPushNotificationService
    {
        Task SendPushNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null);
        Task SendPushNotificationToUserAsync(ulong userId, string title, string body, Dictionary<string, string>? data = null);
        Task SendPushNotificationToMultipleAsync(List<string> deviceTokens, string title, string body, Dictionary<string, string>? data = null);
    }
}
