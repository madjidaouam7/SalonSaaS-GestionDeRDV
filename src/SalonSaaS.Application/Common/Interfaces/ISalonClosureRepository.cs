using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ISalonClosureRepository
{
    Task AddAsync(SalonClosure closure, CancellationToken cancellationToken);

    Task<SalonClosure?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<SalonClosure>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<bool> HasOverlapAsync(Guid salonId, DateTime startDateTime, DateTime endDateTime, Guid? excludedClosureId, CancellationToken cancellationToken);

    void Delete(SalonClosure closure);
}