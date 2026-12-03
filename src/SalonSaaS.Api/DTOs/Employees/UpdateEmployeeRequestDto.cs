namespace SalonSaaS.Api.DTOs.Employees;

public sealed record UpdateEmployeeRequestDto(
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description
);
