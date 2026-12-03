namespace SalonSaaS.Application.Common.Interfaces;

public interface IOwnerRegistrationService
{
    Task<OwnerRegistrationResult> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string salonName,
        CancellationToken cancellationToken);
}

public sealed record OwnerRegistrationResult(
    string UserId,
    string Email,
    Guid SalonId,
    IReadOnlyCollection<string> Roles);
