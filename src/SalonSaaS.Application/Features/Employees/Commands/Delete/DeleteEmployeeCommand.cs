using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.Delete;

public sealed record DeleteEmployeeCommand(Guid Id) : IRequest;
