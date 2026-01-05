using MediatR;
using ViecNhanh.Application.DTOs.Auth;

namespace ViecNhanh.Application.Features.Auth.Register;

public record RegisterCommand(RegisterRequest Request) : IRequest<RegisterResponse>;

public class RegisterResponse
{
    public long UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

