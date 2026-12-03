using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class SalonWorkingPeriodRepository : ISalonWorkingPeriodRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public SalonWorkingPeriodRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(SalonWorkingPeriod workingPeriod, CancellationToken cancellationToken)
    {
        return _dbContext.SalonWorkingPeriods.AddAsync(workingPeriod, cancellationToken).AsTask();
    }

    public Task<bool> HasOverlapAsync(Guid salonId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, Guid? excludedPeriodId, CancellationToken cancellationToken)
    {
        return _dbContext.SalonWorkingPeriods.AnyAsync(x =>
            x.SalonId == salonId &&
            x.DayOfWeek == dayOfWeek &&
            (!excludedPeriodId.HasValue || x.Id != excludedPeriodId.Value) &&
            x.StartTime < endTime &&
            startTime < x.EndTime,
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalonWorkingPeriod>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.SalonWorkingPeriods
            .AsNoTracking()
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
    }

    public Task<SalonWorkingPeriod?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.SalonWorkingPeriods.FirstOrDefaultAsync(
            x => x.Id == id && x.SalonId == salonId,
            cancellationToken);
    }

    public void Delete(SalonWorkingPeriod workingPeriod)
    {
        _dbContext.SalonWorkingPeriods.Remove(workingPeriod);
    }
}