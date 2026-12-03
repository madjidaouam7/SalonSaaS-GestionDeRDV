namespace SalonSaaS.Api.DTOs.Customers;

public sealed record UpdateCustomerRequestDto(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Note
);
