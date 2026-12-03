using MediatR;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetAll;

public record GetAllEmployeeWorkingPeriodsQuery(Guid EmployeeId) : IRequest<GetAllEmployeeWorkingPeriodsResponse>;

public record GetAllEmployeeWorkingPeriodsResponse(
    IReadOnlyCollection<EmployeeWorkingPeriodDto> WorkingPeriods);

public record EmployeeWorkingPeriodDto(
    Guid Id,
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);