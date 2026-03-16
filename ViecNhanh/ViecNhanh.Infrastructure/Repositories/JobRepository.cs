using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Infrastructure.Persistence;
using JobEntity = ViecNhanh.Domain.Entities.Job;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class JobRepository : GenericRepository<JobEntity>, IJobRepository
    {
        public JobRepository(AppDbContext context) : base(context)
        {
        }

        // Override GetAllAsync to only return approved jobs for public access
        public override async Task<IEnumerable<JobEntity>> GetAllAsync()
        {
            return await _dbSet
                .Where(j => j.Status == "OPEN" && j.ModerationStatus == "APPROVED" && j.DeletedAt == null)
                .Include(j => j.Employer)
                .Include(j => j.Category)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobEntity>> SearchNearbyAsync(
            double latitude,
            double longitude,
            double radiusKm,
            ulong? categoryId = null,
            decimal? minSalary = null,
            decimal? maxSalary = null,
            bool? isFlashJob = null,
            bool? verifiedOnly = null,
            int page = 1,
            int pageSize = 20)
        {
            var result = await SearchNearbyWithCountAsync(latitude, longitude, radiusKm, categoryId, minSalary, maxSalary, isFlashJob, verifiedOnly, page, pageSize);
            return result.Items;
        }

        public async Task<(IEnumerable<JobEntity> Items, int TotalCount)> SearchNearbyWithCountAsync(
            double latitude,
            double longitude,
            double radiusKm,
            ulong? categoryId = null,
            decimal? minSalary = null,
            decimal? maxSalary = null,
            bool? isFlashJob = null,
            bool? verifiedOnly = null,
            int page = 1,
            int pageSize = 20)
        {
            // Using raw SQL for spatial query with ST_Distance_Sphere
            // Note: This is a placeholder - will need actual POINT column handling
            var query = _dbSet.Where(j => j.Status == "OPEN" && j.ModerationStatus == "APPROVED" && j.DeletedAt == null);

            if (categoryId.HasValue)
            {
                query = query.Where(j => j.CategoryId == categoryId.Value);
            }

            if (minSalary.HasValue)
            {
                query = query.Where(j => j.SalaryMax >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(j => j.SalaryMin <= maxSalary.Value);
            }

            if (isFlashJob.HasValue)
            {
                query = query.Where(j => j.IsFlashJob == isFlashJob.Value);
            }

            if (verifiedOnly == true)
            {
                query = query.Where(j => j.EmployerVerified);
            }

            // Apply radius bounding box when location provided
            if (latitude != 0 || longitude != 0)
            {
                var radius = radiusKm > 0 ? radiusKm : 10.0;
                var degreeRadius = radius / 111.0; // Approx 1 degree ~= 111 km

                // Note: Job.Location is Point with X = longitude, Y = latitude
                var minLat = latitude - degreeRadius;
                var maxLat = latitude + degreeRadius;
                var minLng = longitude - degreeRadius;
                var maxLng = longitude + degreeRadius;

                query = query.Where(j => j.Location != null
                    && j.Location.X >= minLat && j.Location.X <= maxLat
                    && j.Location.Y >= minLng && j.Location.Y <= maxLng);
            }

            //query = query.Include(j => j.Employer)
            //            .Include(j => j.Category)
            //            .Include(j => j.JobRequiredSkills) // include required skills for match calculations
            //                .ThenInclude(jrs => jrs.Skill)
            //            .OrderByDescending(j => j.CreatedAt);

            var totalCount = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, totalCount);
        }

        public async Task<JobEntity?> GetWithDetailsAsync(ulong jobId)
        {
            return await _dbSet
                .Include(j => j.Employer)
                    .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.Category)
                .Include(j => j.JobMedia)
                .Include(j => j.JobRequiredSkills)
                    .ThenInclude(jrs => jrs.Skill)
                .FirstOrDefaultAsync(j => j.Id == jobId);
        }

        public async Task<IEnumerable<JobEntity>> GetByEmployerAsync(ulong employerId)
        {
            return await _dbSet
                .Where(j => j.EmployerId == employerId && j.DeletedAt == null)
                .Include(j => j.Category)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobEntity>> GetActiveJobsByEmployerAsync(ulong employerId)
        {
            return await _dbSet
                .Where(j => j.EmployerId == employerId && j.Status == "OPEN" && j.DeletedAt == null)
                .Include(j => j.Category)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobEntity>> GetFlashJobsAsync()
        {
            return await _dbSet
                .Where(j => j.IsFlashJob && j.Status == "OPEN" && j.ModerationStatus == "APPROVED" && j.DeletedAt == null && j.FlashDeadlineAt > DateTime.UtcNow)
                .Include(j => j.Employer)
                .Include(j => j.Category)
                .OrderBy(j => j.FlashDeadlineAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobEntity>> GetExpiringJobsAsync(DateTime beforeDate)
        {
            return await _dbSet
                .Where(j => j.Status == "OPEN" && j.ModerationStatus == "APPROVED" && j.ExpiresAt != null && j.ExpiresAt <= beforeDate && j.DeletedAt == null)
                .ToListAsync();
        }

        public async Task<int> GetActiveJobsCountAsync()
        {
            return await _dbSet.CountAsync(j => j.Status == "OPEN" && j.ModerationStatus == "APPROVED" && j.DeletedAt == null);
        }

        public async Task<int> GetJobsCountByEmployerAsync(ulong employerId)
        {
            return await _dbSet.CountAsync(j => j.EmployerId == employerId && j.DeletedAt == null);
        }

        public async Task<bool> HasReachedJobLimitAsync(ulong employerId, int limit)
        {
            var count = await _dbSet.CountAsync(j => j.EmployerId == employerId && j.Status == "OPEN" && j.DeletedAt == null);
            return count >= limit;
        }

        public async Task<List<ulong>> GetSeekerSkillIdsAsync(ulong seekerId)
        {
            return await _context.JobSeekerSkills
                .Where(js => js.UserId == seekerId)
                .Select(js => js.SkillId)
                .ToListAsync();
        }
    }
}
