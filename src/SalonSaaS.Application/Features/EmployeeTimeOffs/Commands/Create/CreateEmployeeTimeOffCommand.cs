using MediatR;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Create;

public sealed record CreateEmployeeTimeOffCommand(
    Guid EmployeeId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason
) : IRequest<CreateEmployeeTimeOffResponse>;

public sealed record CreateEmployeeTimeOffResponse(
    Guid Id,
    Guid EmployeeId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt
);
