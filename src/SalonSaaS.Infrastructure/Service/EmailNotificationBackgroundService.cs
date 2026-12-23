using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Infrastructure.Services;

public sealed class EmailNotificationBackgroundService : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan ProcessingLease = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan SendTimeout = TimeSpan.FromMinutes(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailNotificationBackgroundService> _logger;

    public EmailNotificationBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<EmailNotificationBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            bool processed;

            try
            {
                processed = await ProcessNextAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Erreur lors du traitement de la file des notifications e-mail.");
                processed = false;
            }

            if (!processed)
            {
                try
                {
                    await Task.Delay(PollingInterval, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }

    private async Task<bool> ProcessNextAsync(CancellationToken stoppingToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var notificationRepository = services.GetRequiredService<IEmailNotificationRepository>();
        var nowUtc = DateTime.UtcNow;

        var notification = await notificationRepository.ClaimNextDueAsync(
            nowUtc,
            nowUtc.Subtract(ProcessingLease),
            stoppingToken);

        if (notification is null)
            return false;

        var appointmentRepository = services.GetRequiredService<IAppointmentRepository>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();

        try
        {
            var appointment = await appointmentRepository.GetByIdAsync(
                notification.AppointmentId,
                notification.SalonId,
                stoppingToken);

            if (appointment is null)
                throw new InvalidOperationException("Le rendez-vous associé à la notification est introuvable.");

            if (notification.Type == EmailNotificationType.AppointmentReminder &&
                appointment.Status != AppointmentStatus.Confirmed)
            {
                notification.MarkAsSkipped();
            }
            else
            {
                var salonPhoneNumber = notification.Type == EmailNotificationType.BookingConfirmation
                    ? (await services.GetRequiredService<ISalonRepository>()
                        .GetByIdAsync(notification.SalonId, stoppingToken))?.PhoneNumber
                    : null;

                var sender = services.GetRequiredService<IEmailSender>();
                using var timeout = new CancellationTokenSource(SendTimeout);
                using var sendCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                    stoppingToken,
                    timeout.Token);

                await sender.SendAsync(
                    notification.RecipientEmail,
                    notification.Subject,
                    CreateBody(notification, appointment, salonPhoneNumber),
                    sendCancellation.Token);

                notification.MarkAsSent();
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            var retryAtUtc = GetRetryAtUtc(notification.AttemptCount);
            notification.MarkAsFailed(FormatError(exception), retryAtUtc);
            _logger.LogError(
                exception,
                "Échec de l'envoi de la notification {NotificationId}, tentative {AttemptCount}.",
                notification.Id,
                notification.AttemptCount);
        }

        await unitOfWork.SaveChangesAsync(stoppingToken);
        return true;
    }

    private static string CreateBody(
        EmailNotification notification,
        Appointment appointment,
        string? salonPhoneNumber)
    {
        var startAt = SalonTimeZone.ToSalonTime(appointment.StartAt);
        var serviceNames = string.Join(", ", appointment.Items.Select(item => item.ServiceName));
        var employeeName = notification.Type == EmailNotificationType.BookingConfirmation
            ? string.Join(
                " ",
                appointment.EmployeeName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            : appointment.EmployeeName;
        var appointmentDetails =
            $"le {startAt:dd/MM/yyyy} à {startAt:HH:mm} avec {employeeName} pour {serviceNames}";

        return notification.Type switch
        {
            EmailNotificationType.BookingConfirmation =>
                $"Bonjour {appointment.CustomerName},\n\nVotre rendez-vous est confirmé pour {appointmentDetails}." +
                $"{(appointment.StartAt >= notification.ScheduledAt.AddMinutes(90) ? "\n\nVous recevrez un email de rappel une heure avant votre rendez-vous." : string.Empty)}" +
                $"\n\n{(string.IsNullOrWhiteSpace(salonPhoneNumber) ? "Pour annuler votre rendez-vous, veuillez contacter directement le salon." : $"Pour annuler votre rendez-vous, veuillez contacter directement le salon au {salonPhoneNumber}.")}" +
                "\n\nÀ bientôt.",
            EmailNotificationType.AppointmentReminder =>
                $"Bonjour {appointment.CustomerName},\n\nCeci est un rappel : votre rendez-vous est prévu {appointmentDetails}.\n\nÀ bientôt.",
            EmailNotificationType.SalonOwnerBookingNotification =>
                $"Un nouveau rendez-vous a été confirmé pour {appointment.CustomerName} " +
                $"({appointment.CustomerPhoneNumber}), prévu {appointmentDetails}.",
            _ => throw new InvalidOperationException(
                $"Le type de notification {notification.Type} n'est pas pris en charge.")
        };
    }

    private static DateTime GetRetryAtUtc(int attemptCount)
    {
        var delayMinutes = Math.Min(60, Math.Pow(2, attemptCount));
        return DateTime.UtcNow.AddMinutes(delayMinutes);
    }

    private static string FormatError(Exception exception)
    {
        var message = $"{exception.GetType().Name}: {exception.Message}";
        return message.Length <= 2000 ? message : message[..2000];
    }
}
