using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class EmployeeWorkingPeriodRepository : IEmployeeWorkingPeriodRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public EmployeeWorkingPeriodRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(EmployeeWorkingPeriod workingPeriod, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeWorkingPeriods
            .AddAsync(workingPeriod, cancellationToken)
            .AsTask();
    }

    public Task<EmployeeWorkingPeriod?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeWorkingPeriods
            .FirstOrDefaultAsync(
                x => x.Id == id && x.SalonId == salonId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmployeeWorkingPeriod>> GetAllAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken)
    {
        return await _dbContext.EmployeeWorkingPeriods
            .AsNoTracking()
            .Where(x => x.SalonId == salonId && x.EmployeeId == employeeId)
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(Guid salonId, Guid employeeId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, Guid? excludedPeriodId, CancellationToken cancellationToken)
    {
        var query = _dbContext.EmployeeWorkingPeriods
            .Where(x =>
                x.SalonId == salonId &&
                x.EmployeeId == employeeId &&
                x.DayOfWeek == dayOfWeek &&
                x.StartTime < endTime &&
                startTime < x.EndTime);

        if (excludedPeriodId.HasValue)
            query = query.Where(x => x.Id != excludedPeriodId.Value);

        return query.AnyAsync(cancellationToken);
    }

    public void Delete(EmployeeWorkingPeriod workingPeriod)
    {
        _dbContext.EmployeeWorkingPeriods.Remove(workingPeriod);
    }
}