using MediatR;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Update;

public sealed record UpdateEmployeeTimeOffCommand(
    Guid Id,
    Guid EmployeeId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason
) : IRequest<UpdateEmployeeTimeOffResponse>;

public sealed record UpdateEmployeeTimeOffResponse(
    Guid Id,
    Guid EmployeeId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt
);
