using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IServiceCategoryRepository
{
    Task<bool> ExistsByNameAsync(Guid salonId, string name, Guid? excludedCategoryId, CancellationToken cancellationToken);

    Task AddAsync(ServiceCategory category, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ServiceCategory>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<ServiceCategory?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    void Delete(ServiceCategory category);
}
