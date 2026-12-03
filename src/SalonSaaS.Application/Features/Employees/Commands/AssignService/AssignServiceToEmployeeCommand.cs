using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.AssignService;

public record AssignServiceToEmployeeCommand(
    Guid EmployeeId,
    Guid ServiceId) : IRequest;