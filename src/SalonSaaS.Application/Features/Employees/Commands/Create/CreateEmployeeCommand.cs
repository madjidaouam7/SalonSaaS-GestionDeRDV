using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Employees.Commands.Create;

public sealed record CreateEmployeeCommand(
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description,
    EmployeeWorkingScheduleMode WorkingScheduleMode = EmployeeWorkingScheduleMode.Default
) : IRequest<CreateEmployeeCommandResponse>;

public sealed record CreateEmployeeCommandResponse(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description,
    bool IsActive,
    EmployeeWorkingScheduleMode WorkingScheduleMode,
    DateTime CreatedAt
);
