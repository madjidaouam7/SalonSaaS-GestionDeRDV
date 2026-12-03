using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Auth.RegisterOwner;

public sealed class RegisterOwnerCommandHandler : IRequestHandler<RegisterOwnerCommand, RegisterOwnerResponse>
{
    private readonly IOwnerRegistrationService _ownerRegistrationService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;

    public RegisterOwnerCommandHandler(IOwnerRegistrationService ownerRegistrationService, IJwtTokenService jwtTokenService, IRefreshTokenService refreshTokenService)
    {
        _ownerRegistrationService = ownerRegistrationService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<RegisterOwnerResponse> Handle(RegisterOwnerCommand request, CancellationToken cancellationToken)
    {
        // 1. Créer le compte propriétaire et son salon.
        var registrationResult = await _ownerRegistrationService.RegisterAsync(request.FirstName, request.LastName, request.Email, request.Password, request.SalonName, cancellationToken);

        // 2. Générer l'Access Token.
        var accessToken = _jwtTokenService.GenerateAccessToken(registrationResult.UserId, registrationResult.Email, registrationResult.Roles);

        // 3. Créer le Refresh Token.
        var refreshToken = await _refreshTokenService.CreateAsync(registrationResult.UserId, cancellationToken);

        // 4. Retourner les deux tokens.
        return new RegisterOwnerResponse(
            registrationResult.UserId,
            registrationResult.SalonId,
            accessToken,
            refreshToken);
    }
}
