using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Auth.RefreshToken;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IUserAuthenticationService _userAuthenticationService;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(IRefreshTokenService refreshTokenService, IUserAuthenticationService userAuthenticationService, IJwtTokenService jwtTokenService)
    {
        _refreshTokenService = refreshTokenService;
        _userAuthenticationService = userAuthenticationService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenService.ValidateAsync(request.RefreshToken, cancellationToken);

        if (refreshToken is null)
            throw new InvalidCredentialsException();

        var user = await _userAuthenticationService.GetUserByIdAsync(refreshToken.UserId, cancellationToken);

        if (user is null)
            throw new InvalidCredentialsException();

        // Générer le nouvel Access Token.
        var accessToken = _jwtTokenService.GenerateAccessToken(user.UserId, user.Email, user.Roles);

        // Révoquer l'ancien Refresh Token et créer le nouveau
        // dans une seule transaction.
        var newRefreshToken = await _refreshTokenService.RotateAsync(refreshToken.Id, user.UserId, cancellationToken);

        if (newRefreshToken is null)
            throw new InvalidCredentialsException();

        return new RefreshTokenResponse(accessToken, newRefreshToken);
    }
}
