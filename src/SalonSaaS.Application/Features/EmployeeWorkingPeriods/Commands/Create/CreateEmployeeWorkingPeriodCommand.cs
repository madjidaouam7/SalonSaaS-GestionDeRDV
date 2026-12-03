using MediatR;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Create;

public record CreateEmployeeWorkingPeriodCommand(
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest<CreateEmployeeWorkingPeriodResponse>;

public record CreateEmployeeWorkingPeriodResponse(
    Guid Id,
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);