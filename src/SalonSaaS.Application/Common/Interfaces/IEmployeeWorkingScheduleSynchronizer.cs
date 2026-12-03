using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmployeeWorkingScheduleSynchronizer
{
    Task SynchronizeAsync(Guid salonId, IReadOnlyCollection<SalonWorkingPeriod> salonWorkingPeriods, CancellationToken cancellationToken);
}
