using MediatR;

namespace SalonSaaS.Application.Features.Employees.Queries.GetPhotoStorageKey;

public sealed record GetEmployeePhotoStorageKeyQuery(
    Guid EmployeeId,
    Guid SalonId
) : IRequest<string?>;
