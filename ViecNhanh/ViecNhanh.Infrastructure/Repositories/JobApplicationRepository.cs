using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Repositories;

public class JobApplicationRepository : Repository<JobApplication>, IJobApplicationRepository
{
    public JobApplicationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<JobApplication>> GetByJobIdAsync(long jobId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.JobId == jobId)
            .Include(a => a.Seeker)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<JobApplication>> GetBySeekerIdAsync(long seekerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.SeekerId == seekerId)
            .Include(a => a.Job)
                .ThenInclude(j => j!.Employer)
            .Include(a => a.Job)
                .ThenInclude(j => j!.Category)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasAlreadyAppliedAsync(long jobId, long seekerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(a => a.JobId == jobId && a.SeekerId == seekerId, cancellationToken);
    }

    public async Task<JobApplication?> GetWithDetailsAsync(long applicationId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(a => a.Job)
                .ThenInclude(j => j!.Employer)
            .Include(a => a.Job)
                .ThenInclude(j => j!.Category)
            .Include(a => a.Seeker)
            .Include(a => a.Reviews)
            .FirstOrDefaultAsync(a => a.Id == applicationId, cancellationToken);
    }

    public async Task<IEnumerable<JobApplication>> GetByStatusAsync(ApplicationStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.Status == status)
            .Include(a => a.Job)
            .Include(a => a.Seeker)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByJobIdAsync(long jobId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .CountAsync(a => a.JobId == jobId, cancellationToken);
    }
}

