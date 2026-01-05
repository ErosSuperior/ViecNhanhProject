using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IReportRepository : IRepository<Report>
{
    Task<IEnumerable<Report>> GetPendingReportsAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<IEnumerable<Report>> GetByTargetAsync(ReportTargetType targetType, long targetId, CancellationToken cancellationToken = default);
    Task<int> CountReportsByTargetAsync(ReportTargetType targetType, long targetId, CancellationToken cancellationToken = default);
    Task<Report?> GetWithEvidenceAsync(long reportId, CancellationToken cancellationToken = default);
}

