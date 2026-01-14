using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Features.Auth
{
    public class RegisterCommand : IRequest<RegisterResponse>
    {
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string Password { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string Role { get; set; } = null!; // JOB_SEEKER or EMPLOYER
    }

    public class RegisterResponse
    {
        public ulong UserId { get; set; }
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Handle { get; set; } = null!;
        public string Message { get; set; } = null!;
    }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEmailService _emailService;

        public RegisterCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
        }

        public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException("Email already registered");
            }

            if (!string.IsNullOrWhiteSpace(request.Phone) && await _userRepository.PhoneExistsAsync(request.Phone))
            {
                throw new InvalidOperationException("Phone number already registered");
            }

            // Generate unique handle
            var baseHandle = GenerateHandle(request.DisplayName);
            var handle = baseHandle;
            var counter = 1;
            while (await _userRepository.HandleExistsAsync(handle))
            {
                handle = $"{baseHandle}{counter}";
                counter++;
            }

            // Create user
            var user = new User
            {
                Email = request.Email,
                Phone = request.Phone,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = request.Role,
                DisplayName = request.DisplayName,
                Status = "ACTIVE",
                EmailVerified = false,
                PhoneVerified = false,
                VerifiedBadge = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            // Create user handle
            var userHandle = new UserHandle
            {
                UserId = user.Id,
                Handle = handle,
                CreatedAt = DateTime.UtcNow
            };
            
            // Note: UserHandle should be added via its own repository or context
            // For now, we'll handle it through the context in the repository

            // Send verification email
            await _emailService.SendWelcomeEmailAsync(user.Email, user.DisplayName ?? "User");

            return new RegisterResponse
            {
                UserId = user.Id,
                Email = user.Email,
                Role = user.Role,
                Handle = handle,
                Message = "Registration successful. Please check your email to verify."
            };
        }

        private string GenerateHandle(string displayName)
        {
            // Remove Vietnamese diacritics and special characters
            var handle = displayName.ToLowerInvariant()
                .Replace(" ", "")
                .Replace("đ", "d");
            
            // Remove non-alphanumeric characters
            handle = new string(handle.Where(c => char.IsLetterOrDigit(c)).ToArray());
            
            return handle.Length > 20 ? handle.Substring(0, 20) : handle;
        }
    }
}
