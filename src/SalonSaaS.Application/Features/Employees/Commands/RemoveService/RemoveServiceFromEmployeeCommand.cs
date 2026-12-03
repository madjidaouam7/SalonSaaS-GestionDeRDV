using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.RemoveService;

public record RemoveServiceFromEmployeeCommand(
    Guid EmployeeId,
    Guid ServiceId) : IRequest;