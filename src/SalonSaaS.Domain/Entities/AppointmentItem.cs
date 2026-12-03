
namespace SalonSaaS.Domain.Entities;

public class AppointmentItem
{
    public Guid Id { get; private set; }

    public Guid SalonId { get; private set; }
    public Guid AppointmentId { get; private set; }
    public Guid ServiceId { get; private set; }

    public string ServiceName { get; private set; } = string.Empty;
    public decimal ServicePrice { get; private set; }
    public int ServiceDurationMinutes { get; private set; }

    private AppointmentItem() { }

    public AppointmentItem(Guid salonId, Guid appointmentId, Guid serviceId, string serviceName, decimal servicePrice, int serviceDurationMinutes)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.");

        if (appointmentId == Guid.Empty)
            throw new ArgumentException("Le rendez-vous est obligatoire.");

        if (serviceId == Guid.Empty)
            throw new ArgumentException("Le service est obligatoire.");

        if (string.IsNullOrWhiteSpace(serviceName))
            throw new ArgumentException("Le nom du service est obligatoire.");

        if (servicePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(servicePrice), "Le prix ne peut pas être négatif.");

        if (serviceDurationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(serviceDurationMinutes), "La durée doit être strictement positive.");

        var normalizedName = serviceName.Trim();

        if (normalizedName.Length > 100)
            throw new ArgumentException("Le nom du service ne peut pas dépasser 100 caractères.");

        Id = Guid.NewGuid();

        SalonId = salonId;
        AppointmentId = appointmentId;
        ServiceId = serviceId;

        ServiceName = normalizedName;
        ServicePrice = servicePrice;
        ServiceDurationMinutes = serviceDurationMinutes;
    }
}
