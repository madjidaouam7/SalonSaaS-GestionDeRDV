using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Employees.Queries.GetAll;

public sealed record GetAllEmployeesQuery
    : IRequest<IReadOnlyCollection<GetAllEmployeesResponse>>;

public sealed record GetAllEmployeesResponse(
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
