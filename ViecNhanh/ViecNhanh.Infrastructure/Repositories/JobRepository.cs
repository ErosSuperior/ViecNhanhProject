using Dapper;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Repositories;

public class JobRepository : Repository<Job>, IJobRepository
{
    private readonly string _connectionString;

    public JobRepository(AppDbContext context, string connectionString) : base(context)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Job>> SearchJobsAsync(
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
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(j => j.Employer)
            .Include(j => j.Category)
            .Where(j => j.Status == JobStatus.OPEN);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(j => j.Title.Contains(keyword) || j.Description.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(j => j.CategoryId == categoryId.Value);
        }

        if (salaryMin.HasValue)
        {
            // Note: This is simplified; actual implementation needs to handle Money value object
            query = query.Where(j => j.SalaryMin != null); // && j.SalaryMin.Amount >= salaryMin.Value
        }

        if (jobType.HasValue)
        {
            query = query.Where(j => j.JobType == jobType.Value);
        }

        if (isFlashJob.HasValue)
        {
            query = query.Where(j => j.IsFlashJob == isFlashJob.Value);
        }

        if (verifiedOnly == true)
        {
            query = query.Where(j => j.EmployerVerified);
        }

        var skip = (page - 1) * pageSize;
        return await query
            .OrderByDescending(j => j.IsFlashJob)
            .ThenByDescending(j => j.EmployerVerified)
            .ThenByDescending(j => j.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Job>> GetNearbyJobsAsync(
        double lat,
        double lng,
        int radiusKm,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        // Use Dapper for spatial query performance
        using var connection = new MySqlConnection(_connectionString);
        
        var sql = @"
            SELECT j.*, 
                   ST_Distance_Sphere(
                       j.location,
                       ST_GeomFromText(@point, 4326)
                   ) / 1000 AS distance_km
            FROM jobs j
            WHERE j.status = 'OPEN'
              AND j.deleted_at IS NULL
              AND ST_Distance_Sphere(
                      j.location,
                      ST_GeomFromText(@point, 4326)
                  ) <= @radiusMeters
            ORDER BY distance_km ASC, j.is_flash_job DESC, j.employer_verified DESC
            LIMIT @limit";

        var point = $"POINT({lng} {lat})";
        var radiusMeters = radiusKm * 1000;

        var jobs = await connection.QueryAsync<dynamic>(sql, new { point, radiusMeters, limit });
        
        // Map to entities (simplified - in real app, use proper mapping)
        var jobIds = jobs.Select(j => (long)j.id).ToList();
        return await _dbSet
            .Where(j => jobIds.Contains(j.Id))
            .Include(j => j.Employer)
            .Include(j => j.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Job>> GetJobsByEmployerAsync(
        long employerId,
        JobStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Where(j => j.EmployerId == employerId);

        if (status.HasValue)
        {
            query = query.Where(j => j.Status == status.Value);
        }

        return await query
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Job>> GetFlashJobsAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Where(j => j.IsFlashJob);

        if (activeOnly)
        {
            query = query.Where(j => j.Status == JobStatus.OPEN && j.FlashDeadlineAt > DateTime.UtcNow);
        }

        return await query
            .Include(j => j.Employer)
            .OrderBy(j => j.FlashDeadlineAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(
        string? keyword = null,
        long? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(j => j.Status == JobStatus.OPEN);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(j => j.Title.Contains(keyword) || j.Description.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(j => j.CategoryId == categoryId.Value);
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Job?> GetWithDetailsAsync(long jobId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(j => j.Employer)
            .Include(j => j.Category)
            .Include(j => j.RequiredSkills)
                .ThenInclude(s => s.Skill)
            .Include(j => j.Media)
            .FirstOrDefaultAsync(j => j.Id == jobId, cancellationToken);
    }
}

