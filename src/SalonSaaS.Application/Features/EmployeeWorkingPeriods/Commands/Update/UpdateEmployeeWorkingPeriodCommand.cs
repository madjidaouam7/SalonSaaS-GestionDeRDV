using MediatR;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Update;

public record UpdateEmployeeWorkingPeriodCommand(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest<UpdateEmployeeWorkingPeriodResponse>;

public record UpdateEmployeeWorkingPeriodResponse(
    Guid Id,
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);