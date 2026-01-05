using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Services;

public interface IOtpService
{
    Task<string> GenerateOtpAsync(long? userId, OtpChannel channel, OtpPurpose purpose, string toValue, string? createdIp = null);
    Task<bool> VerifyOtpAsync(string toValue, OtpPurpose purpose, string otpCode);
    string HashOtp(string otpCode);
}

