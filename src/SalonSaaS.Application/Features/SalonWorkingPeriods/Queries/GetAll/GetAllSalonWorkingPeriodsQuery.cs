using MediatR;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Queries.GetAll;

public record GetAllSalonWorkingPeriodsQuery : IRequest<GetAllSalonWorkingPeriodsResponse>;

public record GetAllSalonWorkingPeriodsResponse(
    IReadOnlyCollection<SalonWorkingPeriodDto> WorkingPeriods);

public record SalonWorkingPeriodDto(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);