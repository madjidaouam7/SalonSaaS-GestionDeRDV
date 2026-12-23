using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface IEmailNotificationRepository
{
    Task AddAsync(EmailNotification notification, CancellationToken cancellationToken);

    Task<EmailNotification?> ClaimNextDueAsync(
        DateTime utcNow,
        DateTime staleProcessingBeforeUtc,
        CancellationToken cancellationToken);
}
