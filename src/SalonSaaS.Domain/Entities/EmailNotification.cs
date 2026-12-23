
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Domain.Entities;

public class EmailNotification
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }
    public Guid AppointmentId { get; private set; }

    public EmailNotificationType Type { get; private set; }
    public string RecipientEmail { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;

    public EmailNotificationStatus Status { get; private set; } = EmailNotificationStatus.Pending;

    public DateTime ScheduledAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? ProcessingAt { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private EmailNotification() { } // Utilisé par EF Core.

    public EmailNotification(Guid salonId, Guid appointmentId, EmailNotificationType type, string recipientEmail, string subject, DateTime scheduledAt)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        if (appointmentId == Guid.Empty)
            throw new ArgumentException("Le rendez-vous est obligatoire.", nameof(appointmentId));

        if (!Enum.IsDefined(type))
            throw new ArgumentException("Le type de notification est invalide.", nameof(type));

        if (scheduledAt.Kind != DateTimeKind.Utc)
            throw new ArgumentException("La date de programmation doit être en UTC.", nameof(scheduledAt));

        Id = Guid.NewGuid();
        SalonId = salonId;
        AppointmentId = appointmentId;
        Type = type;
        RecipientEmail = NormalizeRequired(recipientEmail, 254, nameof(recipientEmail));
        Subject = NormalizeRequired(subject, 200, nameof(subject));

        Status = EmailNotificationStatus.Pending;
        ScheduledAt = scheduledAt;
        AttemptCount = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsSent()
    {
        if (Status == EmailNotificationStatus.Sent)
            throw new InvalidOperationException("Cette notification a déjà été envoyée.");

        Status = EmailNotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        ProcessingAt = null;
        LastError = null;
    }

    public void MarkAsFailed(string error)
    {
        if (Status == EmailNotificationStatus.Sent)
            throw new InvalidOperationException("Une notification déjà envoyée ne peut pas être marquée comme échouée.");

        LastError = NormalizeRequired(error, 2000, nameof(error));
        Status = EmailNotificationStatus.Failed;
        ProcessingAt = null;
    }

    public void MarkAsFailed(string error, DateTime retryAt)
    {
        if (retryAt.Kind != DateTimeKind.Utc)
            throw new ArgumentException("La date de reprise doit être en UTC.", nameof(retryAt));

        MarkAsFailed(error);
        ScheduledAt = retryAt;
    }

    public void MarkAsSkipped()
    {
        if (Status == EmailNotificationStatus.Sent)
            throw new InvalidOperationException("Une notification déjà envoyée ne peut pas être ignorée.");

        Status = EmailNotificationStatus.Skipped;
        ProcessingAt = null;
        LastError = null;
    }

    public void RegisterAttempt()
    {
        if (Status == EmailNotificationStatus.Sent)
            throw new InvalidOperationException("Une notification déjà envoyée ne peut pas être retentée.");

        AttemptCount++;
    }

    public void Reschedule(DateTime scheduledAt)
    {
        if (Status == EmailNotificationStatus.Sent)
            throw new InvalidOperationException("Une notification déjà envoyée ne peut pas être reprogrammée.");

        if (scheduledAt.Kind != DateTimeKind.Utc)
            throw new ArgumentException("La date de programmation doit être en UTC.", nameof(scheduledAt));

        ScheduledAt = scheduledAt;
        Status = EmailNotificationStatus.Pending;
        ProcessingAt = null;
        LastError = null;
    }

    private static string NormalizeRequired(string value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Cette information est obligatoire.", parameterName);

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"La valeur ne peut pas dépasser {maxLength} caractères.", parameterName);

        return value;
    }
}
