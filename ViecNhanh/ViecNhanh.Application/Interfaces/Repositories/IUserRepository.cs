using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<Domain.Entities.User>
    {
        Task<Domain.Entities.User?> GetByEmailAsync(string email);
        Task<Domain.Entities.User?> GetByPhoneAsync(string phone);
        Task<Domain.Entities.User?> GetByHandleAsync(string handle);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(string phone);
        Task<bool> HandleExistsAsync(string handle);
        Task<Domain.Entities.User?> GetWithProfileAsync(ulong userId);
        Task<Domain.Entities.User?> GetWithJobSeekerProfileAsync(ulong userId);
        Task<Domain.Entities.User?> GetWithEmployerProfileAsync(ulong userId);
        Task<Domain.Entities.User?> GetWithTrustScoreAsync(ulong userId);
        Task UpdateLoginInfoAsync(ulong userId, string? ipAddress);
    }
}
