using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public async Task<User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Phone == phone, cancellationToken);
    }

    public async Task<User?> GetByHandleAsync(string handle, CancellationToken cancellationToken = default)
    {
        return await _context.UserHandles
            .Include(h => h.User)
            .Where(h => h.Handle == handle.ToLowerInvariant())
            .Select(h => h.User)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public async Task<bool> PhoneExistsAsync(string phone, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(u => u.Phone == phone, cancellationToken);
    }

    public async Task<bool> HandleExistsAsync(string handle, CancellationToken cancellationToken = default)
    {
        return await _context.UserHandles
            .AnyAsync(h => h.Handle == handle.ToLowerInvariant(), cancellationToken);
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(u => u.Role == role)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> GetWithProfileAsync(long userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.JobSeekerProfile)
            .Include(u => u.EmployerProfile)
            .Include(u => u.Handle)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }
}

