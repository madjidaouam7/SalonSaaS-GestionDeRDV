using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public sealed class EmailNotificationRepository : IEmailNotificationRepository
{
    private const int MaxAttempts = 5;

    private readonly SalonSaaSDbContext _dbContext;

    public EmailNotificationRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(EmailNotification notification, CancellationToken cancellationToken)
    {
        await _dbContext.EmailNotifications.AddAsync(notification, cancellationToken);
    }

    public async Task<EmailNotification?> ClaimNextDueAsync(
        DateTime utcNow,
        DateTime staleProcessingBeforeUtc,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var candidateId = await GetNextCandidateIdAsync(
                utcNow,
                staleProcessingBeforeUtc,
                cancellationToken);

            if (candidateId == Guid.Empty)
                return null;

            var claimedCount = await GetClaimableNotifications(
                    candidateId,
                    utcNow,
                    staleProcessingBeforeUtc)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(notification => notification.Status, EmailNotificationStatus.Processing)
                        .SetProperty(notification => notification.ProcessingAt, utcNow)
                        .SetProperty(notification => notification.AttemptCount, notification => notification.AttemptCount + 1),
                    cancellationToken);

            if (claimedCount == 1)
            {
                return await _dbContext.EmailNotifications
                    .SingleAsync(notification => notification.Id == candidateId, cancellationToken);
            }
        }

        return null;
    }

    private Task<Guid> GetNextCandidateIdAsync(
        DateTime utcNow,
        DateTime staleProcessingBeforeUtc,
        CancellationToken cancellationToken)
    {
        return GetClaimableNotifications(null, utcNow, staleProcessingBeforeUtc)
            .OrderBy(notification => notification.ScheduledAt)
            .Select(notification => notification.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private IQueryable<EmailNotification> GetClaimableNotifications(
        Guid? notificationId,
        DateTime utcNow,
        DateTime staleProcessingBeforeUtc)
    {
        return _dbContext.EmailNotifications.Where(notification =>
            (!notificationId.HasValue || notification.Id == notificationId.Value) &&
            (((notification.Status == EmailNotificationStatus.Pending ||
               notification.Status == EmailNotificationStatus.Failed) &&
              notification.ScheduledAt <= utcNow &&
              notification.AttemptCount < MaxAttempts) ||
             (notification.Status == EmailNotificationStatus.Processing &&
              notification.ProcessingAt.HasValue &&
              notification.ProcessingAt.Value <= staleProcessingBeforeUtc)));
    }
}
