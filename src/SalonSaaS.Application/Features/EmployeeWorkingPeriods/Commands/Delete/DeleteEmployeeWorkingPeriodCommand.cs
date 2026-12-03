using MediatR;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Delete;

public record DeleteEmployeeWorkingPeriodCommand(Guid Id) : IRequest;