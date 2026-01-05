using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Features.Auth.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IOtpService _otpService;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IOtpService otpService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _otpService = otpService;
    }

    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var req = request.Request;

        // Check if email already exists
        if (await _userRepository.EmailExistsAsync(req.Email, cancellationToken))
        {
            throw new InvalidOperationException("Email already exists");
        }

        // Hash password
        var passwordHash = _passwordHasher.HashPassword(req.Password);

        // Create user
        var user = new User(req.Email, passwordHash, req.Role);
        
        if (!string.IsNullOrWhiteSpace(req.DisplayName))
        {
            user.UpdateProfile(req.DisplayName, null);
        }

        if (!string.IsNullOrWhiteSpace(req.Phone))
        {
            user.UpdatePhone(req.Phone);
        }

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        // Create unique handle
        var handle = GenerateHandle(req.DisplayName ?? req.Email, user.Id);
        var userHandle = new UserHandle(user.Id, handle);
        // Would need UserHandleRepository to add this

        // Generate OTP for email verification
        var otpCode = await _otpService.GenerateOtpAsync(
            user.Id,
            OtpChannel.EMAIL,
            OtpPurpose.VERIFY_EMAIL,
            user.Email);

        // In real implementation, send email here
        // await _emailService.SendVerificationEmailAsync(user.Email, otpCode);

        return new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Handle = handle,
            Message = "Registration successful. Please check your email to verify."
        };
    }

    private string GenerateHandle(string baseName, long userId)
    {
        var cleaned = new string(baseName.Where(c => char.IsLetterOrDigit(c)).ToArray()).ToLowerInvariant();
        return $"{cleaned}{userId}".Substring(0, Math.Min(50, cleaned.Length + userId.ToString().Length));
    }
}

