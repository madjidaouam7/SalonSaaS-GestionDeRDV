using MediatR;

namespace SalonSaaS.Application.Features.Auth.RegisterOwner;

public sealed record RegisterOwnerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string SalonName
) : IRequest<RegisterOwnerResponse>;

public sealed record RegisterOwnerResponse(
    string UserId,
    Guid SalonId,
    string AccessToken,
    string RefreshToken
);
