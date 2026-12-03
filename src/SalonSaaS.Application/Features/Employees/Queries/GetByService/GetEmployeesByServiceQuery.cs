using MediatR;

namespace SalonSaaS.Application.Features.Employees.Queries.GetByService;

public record GetEmployeesByServiceQuery(Guid ServiceId)
    : IRequest<GetEmployeesByServiceResponse>;

public record GetEmployeesByServiceResponse(
    IReadOnlyCollection<EmployeeByServiceDto> Employees);

public record EmployeeByServiceDto(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhoneNumber,
    string? Email,
    string? PhotoUrl,
    string? Description,
    bool IsActive);