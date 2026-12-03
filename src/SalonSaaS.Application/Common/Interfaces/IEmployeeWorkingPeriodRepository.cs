using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmployeeWorkingPeriodRepository
{
    Task AddAsync(EmployeeWorkingPeriod workingPeriod, CancellationToken cancellationToken);

    Task<EmployeeWorkingPeriod?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<EmployeeWorkingPeriod>> GetAllAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken);

    Task<bool> HasOverlapAsync(Guid salonId, Guid employeeId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, Guid? excludedPeriodId, CancellationToken cancellationToken);

    void Delete(EmployeeWorkingPeriod workingPeriod);
}