using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Employees.Queries.GetById;

public sealed record GetEmployeeByIdQuery(Guid Id)
    : IRequest<GetEmployeeByIdResponse>;

public sealed record GetEmployeeByIdResponse(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    EmployeeWorkingScheduleMode WorkingScheduleMode,
    IReadOnlyCollection<DayOfWeek> DaysOff
);
