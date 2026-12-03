using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IAppointmentRepository
{
    Task AddAsync(Appointment appointment, CancellationToken cancellationToken);

    Task<Appointment?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Appointment>> GetAllAsync(Guid salonId, DateTime? startAt, DateTime? endAt, Guid? employeeId, Guid? customerId, AppointmentStatus? status, CancellationToken cancellationToken);

    Task<bool> HasOverlapAsync(Guid salonId, Guid employeeId, DateTime startAt, DateTime endAt, Guid? excludedAppointmentId, CancellationToken cancellationToken);
}
