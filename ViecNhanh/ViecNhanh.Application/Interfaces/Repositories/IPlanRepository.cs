using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IPlanRepository : IRepository<Plan>
{
    Task<IEnumerable<Plan>> GetActivePlansAsync(UserRole? targetRole = null, CancellationToken cancellationToken = default);
    Task<Plan?> GetWithFeaturesAsync(long planId, CancellationToken cancellationToken = default);
    Task<Plan?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}

