using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface INotificationRepository : IGenericRepository<Domain.Entities.Notification>
    {
        Task<IEnumerable<Domain.Entities.Notification>> GetByUserAsync(ulong userId, int page = 1, int pageSize = 20);
        Task<IEnumerable<Domain.Entities.Notification>> GetUnreadByUserAsync(ulong userId);
        Task<int> GetUnreadCountAsync(ulong userId);
        Task MarkAsReadAsync(ulong notificationId);
        Task MarkAllAsReadAsync(ulong userId);
    }
}
