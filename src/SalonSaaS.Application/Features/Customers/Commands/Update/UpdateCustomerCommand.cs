using MediatR;

namespace SalonSaaS.Application.Features.Customers.Commands.Update;

public sealed record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note
) : IRequest<UpdateCustomerResponse>;

public sealed record UpdateCustomerResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note,
    DateTime CreatedAt
);
