
using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public EmployeeRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Employee employee, CancellationToken cancellationToken)
    {
        return _dbContext.Employees.AddAsync(employee, cancellationToken).AsTask();
    }

    public Task<Employee?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.Employees
            .Include(x => x.DaysOff)
            .FirstOrDefaultAsync(
                x => x.Id == id && x.SalonId == salonId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Employee>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .Include(x => x.DaysOff)
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Employee>> GetByServiceAsync(Guid serviceId, Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .Where(employee =>
                employee.SalonId == salonId &&
                employee.IsActive &&
                _dbContext.EmployeeServices.Any(assignment =>
                    assignment.SalonId == salonId &&
                    assignment.EmployeeId == employee.Id &&
                    assignment.ServiceId == serviceId))
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> IsUsedInAppointmentAsync(Guid employeeId, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.Appointments
            .AnyAsync(
                x => x.EmployeeId == employeeId && x.SalonId == salonId,
                cancellationToken);
    }

    public void Delete(Employee employee)
    {
        _dbContext.Employees.Remove(employee);
    }
}
