
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmployeeRepository
{
    Task AddAsync(Employee employee, CancellationToken cancellationToken);

    Task<Employee?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Employee>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Employee>> GetByServiceAsync(Guid serviceId, Guid salonId, CancellationToken cancellationToken);

    Task<bool> IsUsedInAppointmentAsync(Guid employeeId, Guid salonId, CancellationToken cancellationToken);

    void Delete(Employee employee);
}
