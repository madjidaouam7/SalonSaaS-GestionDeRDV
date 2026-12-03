using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.SetDayOff;

public sealed record SetEmployeeDayOffCommand(
    Guid EmployeeId,
    DayOfWeek DayOfWeek,
    bool IsDayOff
) : IRequest<SetEmployeeDayOffResponse>;

public sealed record SetEmployeeDayOffResponse(
    IReadOnlyCollection<DayOfWeek> DaysOff
);
