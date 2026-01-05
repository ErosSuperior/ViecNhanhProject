using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Task<long?> ValidateAccessTokenAsync(string token);
    string HashToken(string token);
}

