using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface ISubscriptionRepository : IGenericRepository<Domain.Entities.Subscription>
    {
        Task<Domain.Entities.Subscription?> GetActiveSubscriptionAsync(ulong userId);
        Task<IEnumerable<Domain.Entities.Subscription>> GetByUserAsync(ulong userId);
        Task<IEnumerable<Domain.Entities.Subscription>> GetExpiringSubscriptionsAsync(DateTime beforeDate);
        Task<bool> HasActiveSubscriptionAsync(ulong userId);
        Task<Domain.Entities.Subscription?> GetWithUsageAsync(ulong subscriptionId);
    }
}
