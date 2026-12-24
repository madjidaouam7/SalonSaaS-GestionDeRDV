using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }

    public string FirstName { get; private set; } = string.Empty;
    public string? LastName { get; private set; }

    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public string? PhotoUrl { get; private set; }
    public string? PhotoStorageKey { get; private set; }
    public string? Description { get; private set; }

    public bool IsActive { get; private set; } = true;

    public EmployeeWorkingScheduleMode WorkingScheduleMode { get; private set; } = EmployeeWorkingScheduleMode.Default;

    public List<EmployeeDayOff> DaysOff { get; private set; } = [];

    public DateTime CreatedAt { get; private set; }

    private Employee() { } // Utilisé par EF Core.

    public Employee(Guid salonId, string firstName)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        Id = Guid.NewGuid();
        SalonId = salonId;
        FirstName = NormalizeFirstName(firstName);
        WorkingScheduleMode = EmployeeWorkingScheduleMode.Default;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateInformation(string? lastName, string? phoneNumber, string? email, string? photoUrl, string? description)
    {
        var normalizedLastName = NormalizeOptional(lastName, 150, nameof(lastName));
        var normalizedPhone = NormalizeOptional(phoneNumber, 30, nameof(phoneNumber));
        var normalizedEmail = NormalizeOptional(email, 254, nameof(email));
        var normalizedPhotoUrl = NormalizeOptional(photoUrl, 300, nameof(photoUrl));
        var normalizedDescription = NormalizeOptional(description, 1000, nameof(description));

        LastName = normalizedLastName;
        PhoneNumber = normalizedPhone;
        Email = normalizedEmail;
        PhotoUrl = normalizedPhotoUrl;
        Description = normalizedDescription;
    }

    public void UpdateInformation(string? lastName, string? phoneNumber, string? email, string? description)
    {
        var normalizedLastName = NormalizeOptional(lastName, 150, nameof(lastName));
        var normalizedPhone = NormalizeOptional(phoneNumber, 30, nameof(phoneNumber));
        var normalizedEmail = NormalizeOptional(email, 254, nameof(email));
        var normalizedDescription = NormalizeOptional(description, 1000, nameof(description));

        LastName = normalizedLastName;
        PhoneNumber = normalizedPhone;
        Email = normalizedEmail;
        Description = normalizedDescription;
    }

    public void SetPhoto(string? photoUrl, string? photoStorageKey)
    {
        PhotoUrl = NormalizeOptional(photoUrl, 500, nameof(photoUrl));
        PhotoStorageKey = NormalizeOptional(photoStorageKey, 100, nameof(photoStorageKey));
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("L'employé est déjà désactivé.");

        IsActive = false;
    }

    // Réactivation
    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException("L'employé est déjà activé.");

        IsActive = true;
    }

    public void Rename(string firstName)
    {
        FirstName = NormalizeFirstName(firstName);
    }

    public void UseCustomWorkingSchedule()
    {
        WorkingScheduleMode = EmployeeWorkingScheduleMode.Custom;
    }

    public void UseSalonWorkingSchedule()
    {
        WorkingScheduleMode = EmployeeWorkingScheduleMode.Default;
    }

    public bool IsDayOff(DayOfWeek dayOfWeek)
    {
        return DaysOff.Any(dayOff => dayOff.DayOfWeek == dayOfWeek);
    }

    public void SetDayOff(DayOfWeek dayOfWeek, bool isDayOff)
    {
        if (!Enum.IsDefined(dayOfWeek))
            throw new ArgumentException("Le jour de la semaine est invalide.", nameof(dayOfWeek));

        var existingDayOff = DaysOff.SingleOrDefault(x => x.DayOfWeek == dayOfWeek);

        if (isDayOff && existingDayOff is null)
        {
            DaysOff.Add(new EmployeeDayOff(SalonId, Id, dayOfWeek));
        }
        else if (!isDayOff && existingDayOff is not null)
        {
            DaysOff.Remove(existingDayOff);
        }
    }




    private static string NormalizeFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Le prénom de l'employé est obligatoire.", nameof(firstName));

        firstName = firstName.Trim();

        if (firstName.Length > 150)
            throw new ArgumentException("Le prénom ne peut pas dépasser 150 caractères.", nameof(firstName));

        return firstName;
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