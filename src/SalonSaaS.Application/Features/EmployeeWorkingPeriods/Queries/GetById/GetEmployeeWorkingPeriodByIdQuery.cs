using MediatR;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetById;

public record GetEmployeeWorkingPeriodByIdQuery(Guid Id) : IRequest<GetEmployeeWorkingPeriodByIdResponse>;

public record GetEmployeeWorkingPeriodByIdResponse(
    Guid Id,
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);