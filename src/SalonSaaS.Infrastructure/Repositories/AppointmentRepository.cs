using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public AppointmentRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken)
    {
        await _dbContext.Appointments.AddAsync(appointment, cancellationToken);
    }

    public Task<Appointment?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.Appointments
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == id && x.SalonId == salonId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Appointment>> GetAllAsync(
        Guid salonId,
        DateTime? startAt,
        DateTime? endAt,
        Guid? employeeId,
        Guid? customerId,
        AppointmentStatus? status,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Appointments
            .AsNoTracking()
            .Include(x => x.Items)
            .Where(x => x.SalonId == salonId);

        if (startAt.HasValue)
            query = query.Where(x => x.EndAt > startAt.Value);

        if (endAt.HasValue)
            query = query.Where(x => x.StartAt < endAt.Value);

        if (employeeId.HasValue)
            query = query.Where(x => x.EmployeeId == employeeId.Value);

        if (customerId.HasValue)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        return await query
            .OrderBy(x => x.StartAt)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOverlapAsync(
        Guid salonId,
        Guid employeeId,
        DateTime startAt,
        DateTime endAt,
        Guid? excludedAppointmentId,
        CancellationToken cancellationToken)
    {
        return _dbContext.Appointments.AnyAsync(
            x => x.SalonId == salonId &&
                 x.EmployeeId == employeeId &&
                 x.Status != AppointmentStatus.Cancelled &&
                 x.StartAt < endAt &&
                 startAt < x.EndAt &&
                 (!excludedAppointmentId.HasValue || x.Id != excludedAppointmentId.Value),
            cancellationToken);
    }
}
