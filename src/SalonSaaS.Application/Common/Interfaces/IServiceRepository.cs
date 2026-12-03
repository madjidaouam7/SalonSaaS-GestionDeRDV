using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IServiceRepository
{
    Task AddAsync(Service service, CancellationToken cancellationToken);

    Task<Service?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Service>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<bool> ExistsByNameAsync(Guid salonId, Guid serviceCategoryId, string name, Guid? excludedServiceId, CancellationToken cancellationToken);

    void Delete(Service service);

    Task<bool> IsUsedInAppointmentAsync(Guid serviceId, Guid salonId, CancellationToken cancellationToken);
}