using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Infrastructure.Persistence;
using UserEntity = ViecNhanh.Domain.Entities.User;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<UserEntity>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserEntity?> GetByPhoneAsync(string phone)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Phone == phone);
        }

        public async Task<UserEntity?> GetByHandleAsync(string handle)
        {
            return await _dbSet
                .Include(u => u.UserHandle)
                .FirstOrDefaultAsync(u => u.UserHandle != null && u.UserHandle.Handle == handle);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _dbSet.AnyAsync(u => u.Phone == phone);
        }

        public async Task<bool> HandleExistsAsync(string handle)
        {
            return await _context.UserHandles.AnyAsync(h => h.Handle == handle);
        }

        public async Task<UserEntity?> GetWithProfileAsync(ulong userId)
        {
            return await _dbSet
                .Include(u => u.JobSeekerProfile)
                .Include(u => u.EmployerProfileUser)
                .Include(u => u.TrustScoreCache)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<UserEntity?> GetWithJobSeekerProfileAsync(ulong userId)
        {
            return await _dbSet
                .Include(u => u.JobSeekerProfile)
                .Include(u => u.TrustScoreCache)
                .Include(u => u.UserHandle)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<UserEntity?> GetWithEmployerProfileAsync(ulong userId)
        {
            return await _dbSet
                .Include(u => u.EmployerProfileUser)
                .Include(u => u.TrustScoreCache)
                .Include(u => u.UserHandle)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<UserEntity?> GetWithTrustScoreAsync(ulong userId)
        {
            return await _dbSet
                .Include(u => u.TrustScoreCache)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task UpdateLoginInfoAsync(ulong userId, string? ipAddress)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.UtcNow;
                user.LastLoginIp = ipAddress;
                user.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
