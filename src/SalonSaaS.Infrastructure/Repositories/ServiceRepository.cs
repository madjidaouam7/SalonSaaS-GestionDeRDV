using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public sealed class ServiceRepository : IServiceRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public ServiceRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Service service, CancellationToken cancellationToken)
    {
        await _dbContext.Services.AddAsync(service, cancellationToken);
    }

    public async Task<Service?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.Services
            .FirstOrDefaultAsync(
                x => x.Id == id && x.SalonId == salonId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Service>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.Services
            .AsNoTracking()
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        Guid salonId,
        Guid serviceCategoryId,
        string name,
        Guid? excludedServiceId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Services
            .AnyAsync(
                x => x.SalonId == salonId
                     && x.ServiceCategoryId == serviceCategoryId
                     && x.Name == name
                     && (!excludedServiceId.HasValue
                         || x.Id != excludedServiceId.Value),
                cancellationToken);
    }

    public void Delete(Service service)
    {
        _dbContext.Services.Remove(service);
    }

    public async Task<bool> IsUsedInAppointmentAsync(Guid serviceId, Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.AppointmentItems
            .AnyAsync(x => x.ServiceId == serviceId && x.SalonId == salonId, cancellationToken);
    }
}