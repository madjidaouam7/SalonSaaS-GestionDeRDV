using MediatR;

namespace SalonSaaS.Application.Features.Customers.Queries.GetAll;

public sealed record GetAllCustomersQuery : IRequest<IReadOnlyCollection<GetAllCustomersResponse>>;

public sealed record GetAllCustomersResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note,
    DateTime CreatedAt
);
