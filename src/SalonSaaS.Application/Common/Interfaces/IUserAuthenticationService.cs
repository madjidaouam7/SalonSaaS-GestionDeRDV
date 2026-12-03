namespace SalonSaaS.Application.Common.Interfaces;

public interface IUserAuthenticationService
{
    Task<UserAuthenticationResult> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken);

    Task<UserAuthenticationResult?> GetUserByIdAsync(
        string userId,
        CancellationToken cancellationToken);
}

public sealed record UserAuthenticationResult(
    string UserId,
    string Email,
    Guid? SalonId,
    IReadOnlyCollection<string> Roles);