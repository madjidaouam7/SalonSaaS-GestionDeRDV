using MediatR;

namespace SalonSaaS.Application.Features.Auth.RefreshToken;

public sealed record RefreshTokenCommand(
    string RefreshToken
) : IRequest<RefreshTokenResponse>;

public sealed record RefreshTokenResponse(
    string AccessToken,
    string RefreshToken
);
