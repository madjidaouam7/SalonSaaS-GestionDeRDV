using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IRefreshTokenService
{
    Task<string> CreateAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<RefreshToken?> ValidateAsync(
        string token,
        CancellationToken cancellationToken);

    Task RevokeAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken);

    Task<string?> RotateAsync(
        Guid refreshTokenId,
        string userId,
        CancellationToken cancellationToken);
}
