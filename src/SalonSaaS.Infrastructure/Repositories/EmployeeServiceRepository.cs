using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class EmployeeServiceRepository : IEmployeeServiceRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public EmployeeServiceRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AssignToAllActiveEmployeesAsync(Guid salonId, Guid serviceId, CancellationToken cancellationToken)
    {
        var employeeIds = await _dbContext.Employees
            .Where(x => x.SalonId == salonId && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var assignments = employeeIds.Select(employeeId =>
            new EmployeeService(salonId, employeeId, serviceId));

        _dbContext.EmployeeServices.AddRange(assignments);
    }

    public async Task AssignAllActiveServicesToEmployeeAsync(Guid salonId, Guid employeeId, CancellationToken cancellationToken)
    {
        var serviceIds = await _dbContext.Services
            .Where(x => x.SalonId == salonId && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var assignments = serviceIds.Select(serviceId =>
            new EmployeeService(salonId, employeeId, serviceId));

        _dbContext.EmployeeServices.AddRange(assignments);
    }

    public async Task<IReadOnlyCollection<Guid>> GetServiceIdsByEmployeeAsync(Guid employeeId, Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.EmployeeServices
            .AsNoTracking()
            .Where(x =>
                x.EmployeeId == employeeId &&
                x.SalonId == salonId)
            .Select(x => x.ServiceId)
            .ToListAsync(cancellationToken);
    }

    public Task<EmployeeService?> GetAssignmentAsync(Guid salonId, Guid employeeId, Guid serviceId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeServices
            .FirstOrDefaultAsync(x =>
                x.SalonId == salonId &&
                x.EmployeeId == employeeId &&
                x.ServiceId == serviceId,
                cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid salonId, Guid employeeId, Guid serviceId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeServices
            .AnyAsync(x =>
                x.SalonId == salonId &&
                x.EmployeeId == employeeId &&
                x.ServiceId == serviceId,
                cancellationToken);
    }

    public Task AddAsync(EmployeeService assignment, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeServices
            .AddAsync(assignment, cancellationToken)
            .AsTask();
    }

    public void Delete(EmployeeService assignment)
    {
        _dbContext.EmployeeServices.Remove(assignment);
    }
}
