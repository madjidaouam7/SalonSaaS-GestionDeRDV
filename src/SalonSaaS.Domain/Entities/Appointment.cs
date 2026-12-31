using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Domain.Entities;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid EmployeeId { get; private set; }

    public string EmployeeName { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerPhoneNumber { get; private set; } = string.Empty;
    public string? CustomerEmail { get; private set; }

    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }

    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Confirmed;

    public string? InternalNote { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public ICollection<AppointmentItem> Items { get; private set; }
        = new List<AppointmentItem>();

    public decimal TotalPrice => Items.Sum(x => x.ServicePrice);

    public int TotalDurationMinutes => Items.Sum(x => x.ServiceDurationMinutes);

    private Appointment() { }

    public Appointment(
        Guid salonId,
        Guid customerId,
        Guid employeeId,
        string employeeName,
        string customerName,
        string customerPhoneNumber,
        string? customerEmail,
        DateTime startAt)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Le client est obligatoire.");

        if (employeeId == Guid.Empty)
            throw new ArgumentException("L'employé est obligatoire.");

        ValidateDate(startAt, nameof(startAt));

        Id = Guid.NewGuid();
        SalonId = salonId;
        CustomerId = customerId;
        EmployeeId = employeeId;

        EmployeeName = NormalizeRequired(employeeName, 301, nameof(employeeName));
        CustomerName = NormalizeRequired(customerName, 301, nameof(customerName));
        CustomerPhoneNumber = NormalizeRequired(customerPhoneNumber, 20, nameof(customerPhoneNumber));
        CustomerEmail = NormalizeOptional(customerEmail, 254, nameof(customerEmail));

        StartAt = startAt;
        EndAt = startAt;

        Status = AppointmentStatus.Confirmed;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItems(IEnumerable<AppointmentItem> items)
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException("Impossible de modifier les prestations d'un rendez-vous non confirmé.");

        if (Items.Count > 0)
            throw new InvalidOperationException("Les prestations de ce rendez-vous ont déjà été définies.");

        ArgumentNullException.ThrowIfNull(items);

        var newItems = items.ToList();

        if (newItems.Count == 0)
            throw new ArgumentException("Un rendez-vous doit contenir au moins une prestation.");

        if (newItems.Any(x => x.SalonId != SalonId || x.AppointmentId != Id))
            throw new ArgumentException("Toutes les prestations doivent appartenir à ce rendez-vous et à ce salon.");

        if (newItems.Select(x => x.ServiceId).Distinct().Count() != newItems.Count)
            throw new ArgumentException("Un même service ne peut pas être ajouté plusieurs fois.");

        var totalDuration = newItems.Aggregate(0, (total, item) => checked(total + item.ServiceDurationMinutes));

        var calculatedEndAt = StartAt.AddMinutes(totalDuration);

        foreach (var item in newItems)
            Items.Add(item);

        EndAt = calculatedEndAt;
    }

    public void Complete()
    {
        EnsureConfirmed();
        CompletedAt = DateTime.UtcNow;
        Status = AppointmentStatus.Completed;
    }

    public void Cancel(string? reason)
    {
        EnsureConfirmed();
        CancellationReason = NormalizeOptional(reason, 300, nameof(reason));
        CancelledAt = DateTime.UtcNow;
        Status = AppointmentStatus.Cancelled;
    }

    public void MarkAsNoShow()
    {
        EnsureConfirmed();
        Status = AppointmentStatus.NoShow;
    }

    public void UpdateInternalNote(string? note)
    {
        InternalNote = NormalizeOptional(note, 1000, nameof(note));
    }

    private void EnsureConfirmed()
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException("Cette opération est uniquement possible pour un rendez-vous confirmé.");
    }

    private static void ValidateDate(DateTime date, string parameterName)
    {
        if (date.Kind != DateTimeKind.Utc)
            throw new ArgumentException("La date doit être exprimée en UTC.", parameterName);
    }

    private static string NormalizeRequired(string value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Cette valeur est obligatoire.", parameterName);

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
            throw new ArgumentException($"La longueur maximale autorisée est de {maxLength} caractères.", parameterName);

        return normalized;
    }

    private static string? NormalizeOptional(string? value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var normalized = value.Trim();

        if (normalized.Length > maxLength)
            throw new ArgumentException($"La longueur maximale autorisée est de {maxLength} caractères.", parameterName);

        return normalized;
    }
}
