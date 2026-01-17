using Microsoft.EntityFrameworkCore;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

public interface IJobManagementService
{
    Task CloseExpiredJobsAsync();
}

public class JobManagementService : IJobManagementService
{
    private readonly AppDbContext _context;

    public JobManagementService(AppDbContext context)
    {
        _context = context;
    }

    public async Task CloseExpiredJobsAsync()
    {
        var now = DateTime.UtcNow;
        
        var expiredJobs = await _context.Jobs
            .Where(j => j.Status == "OPEN" && j.ExpiresAt != null && j.ExpiresAt < now)
            .ToListAsync();

        foreach (var job in expiredJobs)
        {
            job.Status = "EXPIRED";
            job.UpdatedAt = now;
        }

        if (expiredJobs.Any())
        {
            await _context.SaveChangesAsync();
        }
    }
}
