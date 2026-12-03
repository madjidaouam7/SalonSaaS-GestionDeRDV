using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmployeeTimeOffRepository
{
    Task AddAsync(EmployeeTimeOff timeOff, CancellationToken cancellationToken);

    Task<EmployeeTimeOff?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<EmployeeTimeOff>> GetAllAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken);

    Task<bool> HasOverlapAsync(Guid salonId, Guid employeeId, DateTime startDateTime, DateTime endDateTime, Guid? excludedTimeOffId, CancellationToken cancellationToken);

    void Delete(EmployeeTimeOff timeOff);
}
