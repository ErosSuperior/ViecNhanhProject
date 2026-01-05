using MediatR;
using ViecNhanh.Application.DTOs.Auth;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Features.Auth.Login;

public class LoginQueryHandler : IRequestHandler<LoginQuery, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginQueryHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var req = request.Request;

        // Find user by email or phone
        User? user = null;
        if (req.EmailOrPhone.Contains("@"))
        {
            user = await _userRepository.GetByEmailAsync(req.EmailOrPhone, cancellationToken);
        }
        else
        {
            user = await _userRepository.GetByPhoneAsync(req.EmailOrPhone, cancellationToken);
        }

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(req.Password, user.PasswordHash))
        {
            // Log failed attempt
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        // Check if account is active
        if (user.Status != UserStatus.ACTIVE)
        {
            throw new InvalidOperationException($"Account is {user.Status}");
        }

        // Generate tokens
        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();
        var refreshTokenHash = _jwtService.HashToken(refreshToken);

        // Save refresh token
        var familyId = Guid.NewGuid().ToString();
        var authRefreshToken = new AuthRefreshToken(
            user.Id,
            refreshTokenHash,
            familyId,
            DateTime.UtcNow.AddDays(7));

        // Would need to save via repository
        // await _refreshTokenRepository.AddAsync(authRefreshToken);

        // Update last login
        user.RecordLogin("127.0.0.1"); // Would get from HttpContext
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 3600,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                AvatarUrl = user.AvatarUrl,
                Role = user.Role,
                Verified = user.VerifiedBadge,
                EmailVerified = user.EmailVerified
            }
        };
    }
}

