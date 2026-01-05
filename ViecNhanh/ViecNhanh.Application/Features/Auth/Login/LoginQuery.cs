using MediatR;
using ViecNhanh.Application.DTOs.Auth;

namespace ViecNhanh.Application.Features.Auth.Login;

public record LoginQuery(LoginRequest Request) : IRequest<LoginResponse>;

