using MediatR;

namespace SalonSaaS.Application.Features.Appointments.Commands.Create;

public sealed record CreateAppointmentCommand(
    Guid EmployeeId,
    IReadOnlyCollection<Guid> ServiceIds,
    DateTime StartAt,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note,
    bool IsPublic
) : IRequest<CreateAppointmentCommandResponse>;

public sealed record CreateAppointmentCommandResponse(
    Guid Id,
    string EmployeeName,
    string CustomerName,
    string CustomerPhoneNumber,
    DateTime StartAt,
    DateTime EndAt,
    decimal TotalPrice,
    int TotalDurationMinutes,
    string Status
);
