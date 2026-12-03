using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public sealed class ServiceCategoryRepository : IServiceCategoryRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public ServiceCategoryRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsByNameAsync(Guid salonId, string name, Guid? excludedCategoryId, CancellationToken cancellationToken)
    {
        return await _dbContext.ServiceCategories
            .AnyAsync(
                x => x.SalonId == salonId && x.Name == name &&
                (!excludedCategoryId.HasValue || x.Id != excludedCategoryId.Value),
                cancellationToken);
    }

    public async Task AddAsync(ServiceCategory category, CancellationToken cancellationToken)
    {
        await _dbContext.ServiceCategories.AddAsync(category, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ServiceCategory>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.ServiceCategories
            .AsNoTracking()
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceCategory?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.ServiceCategories
            .FirstOrDefaultAsync(
                x => x.Id == id && x.SalonId == salonId,
                cancellationToken);
    }

    public void Delete(ServiceCategory category)
    {
        _dbContext.ServiceCategories.Remove(category);
    }

}
