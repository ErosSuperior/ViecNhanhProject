using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class JobApplicationRepository : GenericRepository<Domain.Entities.Application>, IJobApplicationRepository
    {
        public JobApplicationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Domain.Entities.Application?> GetWithDetailsAsync(ulong applicationId)
        {
            return await _dbSet
                .Include(a => a.Job)
                    .ThenInclude(j => j.Employer)
                .Include(a => a.Seeker)
                .FirstOrDefaultAsync(a => a.Id == applicationId);
        }

        public async Task<IEnumerable<Domain.Entities.Application>> GetByJobAsync(ulong jobId)
        {
            return await _dbSet
                .Where(a => a.JobId == jobId)
                .Include(a => a.Seeker)
                    .ThenInclude(s => s.TrustScoreCache)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Application>> GetBySeekerAsync(ulong seekerId)
        {
            return await _dbSet
                .Where(a => a.SeekerId == seekerId)
                .Include(a => a.Job)
                    .ThenInclude(j => j.Employer)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        public async Task<bool> HasAppliedAsync(ulong seekerId, ulong jobId)
        {
            return await _dbSet.AnyAsync(a => a.SeekerId == seekerId && a.JobId == jobId);
        }

        public async Task<int> GetPendingCountByJobAsync(ulong jobId)
        {
            return await _dbSet.CountAsync(a => a.JobId == jobId && a.Status == "PENDING");
        }

        public async Task<int> GetAcceptedCountByJobAsync(ulong jobId)
        {
            return await _dbSet.CountAsync(a => a.JobId == jobId && a.Status == "ACCEPTED");
        }

        public async Task<IEnumerable<Domain.Entities.Application>> GetRecentApplicationsAsync(ulong seekerId, int count = 10)
        {
            return await _dbSet
                .Where(a => a.SeekerId == seekerId)
                .Include(a => a.Job)
                .OrderByDescending(a => a.AppliedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
