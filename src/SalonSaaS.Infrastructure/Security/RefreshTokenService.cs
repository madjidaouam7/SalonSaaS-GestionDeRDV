using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Security;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly SalonSaaSDbContext _dbContext;
    private readonly int _expirationDays;

    public RefreshTokenService(
        SalonSaaSDbContext dbContext,
        IConfiguration configuration)
    {
        _dbContext = dbContext;

        _expirationDays = configuration.GetValue<int>("Jwt:RefreshTokenExpirationDays");

        if (_expirationDays <= 0)
        {
            throw new InvalidOperationException("La durée de validité du Refresh Token doit être supérieure à zéro.");
        }
    }

    public async Task<string> CreateAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        var tokenHash = ComputeHash(rawToken);

        var refreshToken = new RefreshToken(
            userId,
            tokenHash,
            DateTime.UtcNow.AddDays(_expirationDays));

        _dbContext.RefreshTokens.Add(refreshToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return rawToken;
    }

    public async Task<RefreshToken?> ValidateAsync(
        string token,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var tokenHash = ComputeHash(token);

        var refreshToken = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(
                rt => rt.TokenHash == tokenHash,
                cancellationToken);

        if (refreshToken is null || !refreshToken.IsActive)
            return null;

        return refreshToken;
    }

    public async Task RevokeAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        refreshToken.Revoke();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string ComputeHash(string token)
    {
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }

    public async Task<string?> RotateAsync(
    Guid refreshTokenId,
    string userId,
    CancellationToken cancellationToken)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var now = DateTime.UtcNow;

        // Révoquer l'ancien token uniquement s'il est encore actif.
        var affectedRows = await _dbContext.RefreshTokens
            .Where(rt =>
                rt.Id == refreshTokenId &&
                rt.RevokedAt == null &&
                rt.ExpiresAt > now)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    rt => rt.RevokedAt,
                    now),
                cancellationToken);

        if (affectedRows == 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        // Générer le nouveau token.
        var rawToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var tokenHash = ComputeHash(rawToken);

        var newRefreshToken = new RefreshToken(
            userId,
            tokenHash,
            now.AddDays(_expirationDays));

        _dbContext.RefreshTokens.Add(newRefreshToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return rawToken;
    }
}
