using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ViecNhanh.Application.Common.Exceptions;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;

namespace ViecNhanh.Application.Features.Auth
{
    public class LoginCommand : IRequest<LoginResponse>
    {
        public string EmailOrPhone { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }
    }

    public class LoginResponse
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public int ExpiresIn { get; set; }
        public UserDto User { get; set; } = null!;
    }

    public class UserDto
    {
        public ulong Id { get; set; }
        public string Email { get; set; } = null!;
        public string? DisplayName { get; set; }
        public string Role { get; set; } = null!;
        public bool Verified { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Find user by email or phone
            var user = await _userRepository.GetByEmailAsync(request.EmailOrPhone);
            if (user == null && request.EmailOrPhone.StartsWith("+"))
            {
                user = await _userRepository.GetByPhoneAsync(request.EmailOrPhone);
            }

            if (user == null)
            {
                throw new UnauthorizedException("Invalid credentials");
            }

            // Verify password
            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedException("Invalid credentials");
            }

            // Check if account is suspended
            if (user.Status == "SUSPENDED")
            {
                throw new ForbiddenException("Account has been suspended");
            }

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.Role, user.VerifiedBadge);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Store refresh token
            await _jwtService.CreateRefreshTokenAsync(
                user.Id,
                refreshToken,
                request.DeviceInfo ?? "Unknown",
                request.IpAddress ?? "0.0.0.0"
            );

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            user.LastLoginIp = request.IpAddress;
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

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
                    Role = user.Role,
                    Verified = user.VerifiedBadge
                }
            };
        }
    }
}
