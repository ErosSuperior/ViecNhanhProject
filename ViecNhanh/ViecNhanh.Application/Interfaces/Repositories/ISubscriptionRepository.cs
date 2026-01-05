using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<Subscription?> GetActiveSubscriptionAsync(long userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Subscription>> GetUserSubscriptionsAsync(long userId, CancellationToken cancellationToken = default);
    Task<Subscription?> GetWithPlanAndFeaturesAsync(long subscriptionId, CancellationToken cancellationToken = default);
}

