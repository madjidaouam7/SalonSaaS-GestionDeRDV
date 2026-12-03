using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Appointments.Commands.ChangeStatus;

public sealed record ChangeAppointmentStatusCommand(
    Guid AppointmentId,
    AppointmentStatus Status,
    string? CancellationReason
) : IRequest<ChangeAppointmentStatusCommandResponse>;

public sealed record ChangeAppointmentStatusCommandResponse(
    Guid Id,
    AppointmentStatus Status,
    string? CancellationReason,
    DateTime? CancelledAt
);
