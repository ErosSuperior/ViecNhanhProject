using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(ulong userId, string email, string role, bool verified);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token);
        ulong? GetUserIdFromToken(string token);
        Task<string> CreateRefreshTokenAsync(ulong userId, string tokenHash, string deviceInfo, string ipAddress);
        Task<bool> ValidateRefreshTokenAsync(string tokenHash, ulong userId);
        Task RevokeRefreshTokenAsync(string tokenHash);
        Task RevokeAllUserTokensAsync(ulong userId);
    }
}
