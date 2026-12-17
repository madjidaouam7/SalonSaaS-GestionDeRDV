using SalonSaaS.Domain;

namespace SalonSaaS.Domain.Entities;

public class SalonClosure
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }

    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }

    public string? Reason { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private SalonClosure() { } // Utilisé par EF Core.

    public SalonClosure(Guid salonId, DateTime startDateTime, DateTime endDateTime, string? reason)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        if (startDateTime < SalonTimeZone.Now)
            throw new ArgumentException("La date et l'heure de début ne peuvent pas être dans le passé.", nameof(startDateTime));

        if (startDateTime >= endDateTime)
            throw new ArgumentException("L'heure de fin doit être postérieure à l'heure de début.");

        var normalizedReason = NormalizeOptional(reason, 300, nameof(reason));

        Id = Guid.NewGuid();
        SalonId = salonId;
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
        Reason = normalizedReason;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateTimeOff(DateTime startDateTime, DateTime endDateTime, string? reason)
    {
        if (startDateTime >= endDateTime)
            throw new ArgumentException("L'heure de fin doit être postérieure à l'heure de début.");

        if (startDateTime < SalonTimeZone.Now)
            throw new ArgumentException("La date et l'heure de début ne peuvent pas être dans le passé.", nameof(startDateTime));

        var normalizedReason = NormalizeOptional(reason, 300, nameof(reason));

        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
        Reason = normalizedReason;
    }

    private static string? NormalizeOptional(string? value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.Length > maxLength)
            throw new ArgumentException($"La valeur ne peut pas dépasser {maxLength} caractères.", parameterName);

        return value;
    }
}