using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IJobRepository : IRepository<Job>
{
    Task<IEnumerable<Job>> SearchJobsAsync(
        string? keyword = null,
        long? categoryId = null,
        double? lat = null,
        double? lng = null,
        int? radiusKm = null,
        decimal? salaryMin = null,
        decimal? salaryMax = null,
        JobType? jobType = null,
        bool? isFlashJob = null,
        bool? verifiedOnly = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Job>> GetNearbyJobsAsync(
        double lat,
        double lng,
        int radiusKm,
        int limit = 20,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Job>> GetJobsByEmployerAsync(
        long employerId,
        JobStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Job>> GetFlashJobsAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    Task<int> GetTotalCountAsync(
        string? keyword = null,
        long? categoryId = null,
        CancellationToken cancellationToken = default);

    Task<Job?> GetWithDetailsAsync(long jobId, CancellationToken cancellationToken = default);
}

