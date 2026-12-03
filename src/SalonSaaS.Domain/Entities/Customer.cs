namespace SalonSaaS.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Note { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Customer() { } // Utilisé par EF Core.

    public Customer(Guid salonId, string firstName, string lastName, string phoneNumber, string? email = null, string? note = null)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        Id = Guid.NewGuid();
        SalonId = salonId;
        FirstName = NormalizeFirstName(firstName);
        LastName = NormalizeLastName(lastName);
        PhoneNumber = NormalizePhoneNumber(phoneNumber);
        Email = NormalizeOptional(email, 254, nameof(email));
        Note = NormalizeOptional(note, 1000, nameof(note));
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateInformation(string firstName, string lastName, string phoneNumber, string? email, string? note)
    {
        var normalizedFirstName = NormalizeFirstName(firstName);
        var normalizedLastName = NormalizeLastName(lastName);
        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        var normalizedEmail = NormalizeOptional(email, 254, nameof(email));
        var normalizedNote = NormalizeOptional(note, 1000, nameof(note));

        FirstName = normalizedFirstName;
        LastName = normalizedLastName;
        PhoneNumber = normalizedPhone;
        Email = normalizedEmail;
        Note = normalizedNote;
    }




    private static string NormalizeFirstName(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Le prénom du client est obligatoire.", nameof(firstName));

        firstName = firstName.Trim();

        if (firstName.Length > 150)
            throw new ArgumentException("Le prénom ne peut pas dépasser 150 caractères.", nameof(firstName));

        return firstName;
    }

    private static string NormalizeLastName(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Le nom du client est obligatoire.", nameof(lastName));

        lastName = lastName.Trim();

        if (lastName.Length > 150)
            throw new ArgumentException("Le nom ne peut pas dépasser 150 caractères.", nameof(lastName));

        return lastName;
    }

    private static string NormalizePhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Le numéro du client est obligatoire.", nameof(phoneNumber));

        phoneNumber = phoneNumber.Trim();

        // Suppression des séparateurs courants.
        phoneNumber = phoneNumber
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace(".", "");

        if (phoneNumber.Length > 20)
            throw new ArgumentException("Le numéro ne peut pas dépasser 20 caractères.", nameof(phoneNumber));

        return phoneNumber;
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