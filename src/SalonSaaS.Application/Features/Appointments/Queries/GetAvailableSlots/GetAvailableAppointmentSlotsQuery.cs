using MediatR;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetAvailableSlots;

public sealed record GetAvailableAppointmentSlotsQuery(
    Guid EmployeeId,
    IReadOnlyCollection<Guid> ServiceIds,
    DateOnly Date
) : IRequest<IReadOnlyCollection<AvailableAppointmentSlotResponse>>;

public sealed record AvailableAppointmentSlotResponse(
    DateTime StartAt,
    DateTime EndAt,
    bool IsAvailable
);