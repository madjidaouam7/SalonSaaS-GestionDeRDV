using MediatR;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Update;

public record UpdateSalonWorkingPeriodCommand(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime) : IRequest;