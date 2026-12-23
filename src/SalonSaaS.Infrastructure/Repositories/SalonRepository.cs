using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public sealed class SalonRepository : ISalonRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public SalonRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Salon?> GetByIdAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.Salons
            .AsNoTracking()
            .SingleOrDefaultAsync(salon => salon.Id == salonId, cancellationToken);
    }

    public Task<Salon?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        return _dbContext.Salons
            .AsNoTracking()
            .SingleOrDefaultAsync(salon => salon.Slug == slug, cancellationToken);
    }

    public Task<bool> SlugExistsAsync(string slug, Guid? excludedSalonId, CancellationToken cancellationToken)
    {
        return _dbContext.Salons
            .AnyAsync(s => s.Slug == slug && (!excludedSalonId.HasValue || s.Id != excludedSalonId.Value), cancellationToken);
    }
}