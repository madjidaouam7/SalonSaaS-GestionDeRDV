using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserAuthenticationService _authenticationService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;

    public LoginCommandHandler(IUserAuthenticationService authenticationService, IJwtTokenService jwtTokenService, IRefreshTokenService refreshTokenService)
    {
        _authenticationService = authenticationService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _authenticationService.AuthenticateAsync(request.Email, request.Password, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user.UserId, user.Email, user.Roles);

        var refreshToken = await _refreshTokenService.CreateAsync(user.UserId, cancellationToken);

        return new LoginResponse(user.UserId, user.SalonId, accessToken, refreshToken);
    }
}
