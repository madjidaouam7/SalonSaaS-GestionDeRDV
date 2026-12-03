using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetAll;

public sealed record GetAllAppointmentsQuery(
    DateTime? StartAt,
    DateTime? EndAt,
    Guid? EmployeeId,
    Guid? CustomerId,
    AppointmentStatus? Status
) : IRequest<IReadOnlyCollection<GetAllAppointmentsQueryResponse>>;

public sealed record GetAllAppointmentsQueryResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string CustomerPhoneNumber,
    Guid EmployeeId,
    string EmployeeName,
    DateTime StartAt,
    DateTime EndAt,
    AppointmentStatus Status,
    string? InternalNote,
    string? CancellationReason,
    DateTime? CancelledAt,
    decimal TotalPrice,
    int TotalDurationMinutes,
    IReadOnlyCollection<AppointmentItemResponse> Items
);

public sealed record AppointmentItemResponse(
    Guid ServiceId,
    string ServiceName,
    decimal ServicePrice,
    int ServiceDurationMinutes
);