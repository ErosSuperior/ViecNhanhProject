using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.DTOs.Auth;

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public UserRole Role { get; set; }
}

