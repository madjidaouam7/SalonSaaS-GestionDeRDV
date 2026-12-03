using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.ChangeStatus;

public sealed record ChangeEmployeeStatusCommand(
    Guid Id,
    bool IsActive
) : IRequest;
