
using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class EmployeeTimeOffRepository : IEmployeeTimeOffRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public EmployeeTimeOffRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(EmployeeTimeOff timeOff, CancellationToken cancellationToken)
    {
        await _dbContext.EmployeeTimeOffs.AddAsync(timeOff, cancellationToken);
    }

    public Task<EmployeeTimeOff?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeTimeOffs
            .FirstOrDefaultAsync(x => x.Id == id && x.SalonId == salonId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmployeeTimeOff>> GetAllAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken)
    {
        return await _dbContext.EmployeeTimeOffs
            .AsNoTracking()
            .Where(x => x.SalonId == salonId && x.EmployeeId == employeeId)
            .OrderBy(x => x.StartDateTime)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(Guid salonId, Guid employeeId, DateTime startDateTime, DateTime endDateTime, Guid? excludedTimeOffId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeTimeOffs.AnyAsync(x =>
            x.SalonId == salonId &&
            x.EmployeeId == employeeId &&
            (!excludedTimeOffId.HasValue || x.Id != excludedTimeOffId.Value) &&
            x.StartDateTime < endDateTime &&
            startDateTime < x.EndDateTime,
            cancellationToken);
    }

    public void Delete(EmployeeTimeOff timeOff)
    {
        _dbContext.EmployeeTimeOffs.Remove(timeOff);
    }
}
