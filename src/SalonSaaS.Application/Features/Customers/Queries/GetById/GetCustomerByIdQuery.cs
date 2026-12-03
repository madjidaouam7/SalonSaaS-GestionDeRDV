using MediatR;

namespace SalonSaaS.Application.Features.Customers.Queries.GetById;

public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<GetCustomerByIdResponse>;

public sealed record GetCustomerByIdResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note,
    DateTime CreatedAt
);
