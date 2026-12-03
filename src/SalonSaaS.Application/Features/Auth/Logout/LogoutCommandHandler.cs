using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Auth.Logout;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenService _refreshTokenService;

    public LogoutCommandHandler(IRefreshTokenService refreshTokenService)
    {
        _refreshTokenService = refreshTokenService;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenService.ValidateAsync(request.RefreshToken, cancellationToken);

        if (refreshToken is null)
            return;

        await _refreshTokenService.RevokeAsync(refreshToken, cancellationToken);
    }
}
