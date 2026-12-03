using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;

namespace SalonSaaS.Infrastructure.Services;

public sealed class SalonContextService : ISalonContextService
{
    private readonly SalonSaaSDbContext _dbContext;
    private readonly ICurrentUserService _currentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SalonContextService(
        SalonSaaSDbContext dbContext,
        ICurrentUserService currentUser,
        IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _httpContextAccessor = httpContextAccessor;
    }


    public async Task<Salon?> GetCurrentSalonAsync(CancellationToken cancellationToken)
    {
        if (_currentUser.IsAuthenticated)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("Utilisateur non authentifié.");

            return await _dbContext.Salons.SingleOrDefaultAsync(x => x.OwnerId == userId, cancellationToken);
        }

        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext is null)
            return null;

        var slug = httpContext.Request.Headers["X-Salon-Slug"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(slug))
        {
            var host = httpContext.Request.Host.Host;

            if (!string.IsNullOrWhiteSpace(host) &&
                !host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            {
                slug = host.Split('.')[0];
            }
        }

        if (string.IsNullOrWhiteSpace(slug))
            return null;

        return await _dbContext.Salons.SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);
    }


    public async Task<Guid?> GetCurrentSalonIdAsync(CancellationToken cancellationToken)
    {
        var salon = await GetCurrentSalonAsync(cancellationToken);
        return salon?.Id;
    }
}
