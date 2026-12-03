using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmployeeServiceRepository
{
    Task AssignToAllActiveEmployeesAsync(Guid salonId, Guid serviceId, CancellationToken cancellationToken);

    Task AssignAllActiveServicesToEmployeeAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Guid>> GetServiceIdsByEmployeeAsync(Guid employeeId, Guid salonId, CancellationToken cancellationToken);

    Task<EmployeeService?> GetAssignmentAsync(Guid salonId, Guid employeeId, Guid serviceId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid salonId, Guid employeeId, Guid serviceId, CancellationToken cancellationToken);

    Task AddAsync(EmployeeService assignment, CancellationToken cancellationToken);

    void Delete(EmployeeService assignment);
}
