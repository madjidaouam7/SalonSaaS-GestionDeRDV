using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ISalonWorkingPeriodRepository
{
    Task AddAsync(SalonWorkingPeriod workingPeriod, CancellationToken cancellationToken);

    Task<bool> HasOverlapAsync(Guid salonId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, Guid? excludedPeriodId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<SalonWorkingPeriod>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<SalonWorkingPeriod?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    void Delete(SalonWorkingPeriod workingPeriod);
}