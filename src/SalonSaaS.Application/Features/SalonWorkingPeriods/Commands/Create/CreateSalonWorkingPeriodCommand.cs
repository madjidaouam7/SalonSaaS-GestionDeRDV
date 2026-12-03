using MediatR;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Create;

public sealed record CreateSalonWorkingPeriodCommand(
    IReadOnlyCollection<DayOfWeek> DaysOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime
) : IRequest<IReadOnlyCollection<CreateSalonWorkingPeriodResponse>>;

public sealed record CreateSalonWorkingPeriodResponse(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime
);