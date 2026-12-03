using MediatR;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Delete;

public sealed record DeleteEmployeeTimeOffCommand(
    Guid Id,
    Guid EmployeeId
) : IRequest;
