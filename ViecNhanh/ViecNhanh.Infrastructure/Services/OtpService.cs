using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

public class OtpService : IOtpService
{
    private readonly AppDbContext _context;

    public OtpService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateOtpAsync(
        long? userId,
        OtpChannel channel,
        OtpPurpose purpose,
        string toValue,
        string? createdIp = null)
    {
        // Generate 6-digit OTP
        var otpCode = GenerateRandomOtp();
        var otpHash = HashOtp(otpCode);
        var expiresAt = DateTime.UtcNow.AddMinutes(10);

        var otp = new AuthOtp(userId, channel, purpose, toValue, otpHash, expiresAt, createdIp);
        
        await _context.AuthOtps.AddAsync(otp);
        await _context.SaveChangesAsync();

        return otpCode;
    }

    public async Task<bool> VerifyOtpAsync(string toValue, OtpPurpose purpose, string otpCode)
    {
        var otpHash = HashOtp(otpCode);

        var otp = await _context.AuthOtps
            .Where(o => o.ToValue == toValue && o.Purpose == purpose && o.OtpHash == otpHash)
            .Where(o => o.ExpiresAt > DateTime.UtcNow && o.ConsumedAt == null)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp == null || !otp.CanAttempt())
            return false;

        otp.Consume();
        await _context.SaveChangesAsync();

        return true;
    }

    public string HashOtp(string otpCode)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(otpCode);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hashBytes);
    }

    private static string GenerateRandomOtp()
    {
        return Random.Shared.Next(100000, 999999).ToString();
    }
}

