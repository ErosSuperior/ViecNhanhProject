using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;
using AuthRefreshToken = ViecNhanh.Domain.Entities.AuthRefreshToken;

namespace ViecNhanh.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly string _secret;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _accessTokenExpiryMinutes;
        private readonly int _refreshTokenExpiryDays;

        public JwtService(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
            _secret = configuration["Jwt:Secret"] ?? throw new ArgumentNullException("Jwt:Secret not configured");
            _issuer = configuration["Jwt:Issuer"] ?? "ViecNhanh";
            _audience = configuration["Jwt:Audience"] ?? "ViecNhanh";
            _accessTokenExpiryMinutes = int.Parse(configuration["Jwt:AccessTokenExpiryMinutes"] ?? "60");
            _refreshTokenExpiryDays = int.Parse(configuration["Jwt:RefreshTokenExpiryDays"] ?? "7");
        }

        public string GenerateAccessToken(ulong userId, string email, string role, bool verified)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim("verified", verified.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_secret);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        public ulong? GetUserIdFromToken(string token)
        {
            var principal = ValidateToken(token);
            var userIdClaim = principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            
            if (userIdClaim != null && ulong.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }
            
            return null;
        }

        public async Task<string> CreateRefreshTokenAsync(ulong userId, string tokenHash, string deviceInfo, string ipAddress)
        {
            var refreshToken = new AuthRefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(tokenHash),
                UserAgent = deviceInfo,
                CreatedIp = ipAddress,
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays),
                FamilyId = Guid.NewGuid()
            };

            _context.AuthRefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return tokenHash;
        }

        public async Task<bool> ValidateRefreshTokenAsync(string tokenHash, ulong userId)
        {
            var hashedToken = HashToken(tokenHash);
            var token = await _context.AuthRefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hashedToken && t.UserId == userId);

            if (token == null || token.RevokedAt != null || token.ExpiresAt < DateTime.UtcNow)
            {
                return false;
            }

            return true;
        }

        public async Task RevokeRefreshTokenAsync(string tokenHash)
        {
            var hashedToken = HashToken(tokenHash);
            var token = await _context.AuthRefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hashedToken);

            if (token != null && token.RevokedAt == null)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokeReason = "User logout";
                await _context.SaveChangesAsync();
            }
        }

        public async Task RevokeAllUserTokensAsync(ulong userId)
        {
            var tokens = await _context.AuthRefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokeReason = "Revoke all tokens";
            }

            await _context.SaveChangesAsync();
        }

        private string HashToken(string token)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
