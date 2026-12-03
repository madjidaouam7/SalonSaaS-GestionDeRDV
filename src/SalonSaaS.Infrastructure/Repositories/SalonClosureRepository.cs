using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class SalonClosureRepository : ISalonClosureRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public SalonClosureRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(SalonClosure closure, CancellationToken cancellationToken)
    {
        return _dbContext.SalonClosures.AddAsync(closure, cancellationToken).AsTask();
    }

    public Task<SalonClosure?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.SalonClosures.FirstOrDefaultAsync(
            x => x.Id == id && x.SalonId == salonId,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalonClosure>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.SalonClosures
            .AsNoTracking()
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(Guid salonId, DateTime startDateTime, DateTime endDateTime, Guid? excludedClosureId, CancellationToken cancellationToken)
    {
        return _dbContext.SalonClosures.AnyAsync(x =>
            x.SalonId == salonId &&
            (!excludedClosureId.HasValue || x.Id != excludedClosureId.Value) &&
            x.StartDateTime < endDateTime &&
            startDateTime < x.EndDateTime,
            cancellationToken);
    }

    public void Delete(SalonClosure closure)
    {
        _dbContext.SalonClosures.Remove(closure);
    }
}