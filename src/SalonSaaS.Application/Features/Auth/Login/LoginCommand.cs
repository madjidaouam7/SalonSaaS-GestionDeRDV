using MediatR;

namespace SalonSaaS.Application.Features.Auth.Login;

public sealed record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResponse>;

public sealed record LoginResponse(
    string UserId,
    Guid? SalonId,
    string AccessToken,
    string RefreshToken);
