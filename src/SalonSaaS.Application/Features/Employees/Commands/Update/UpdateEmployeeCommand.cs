using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.Update;

public sealed record UpdateEmployeeCommand(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description
) : IRequest<UpdateEmployeeCommandResponse>;

public sealed record UpdateEmployeeCommandResponse(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description,
    bool IsActive,
    DateTime CreatedAt
);
