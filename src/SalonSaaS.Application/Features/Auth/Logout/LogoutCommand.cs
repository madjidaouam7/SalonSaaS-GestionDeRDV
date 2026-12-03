using MediatR;

namespace SalonSaaS.Application.Features.Auth.Logout;

public sealed record LogoutCommand(
    string RefreshToken
) : IRequest;
