namespace SalonSaaS.Domain.Entities;

public class Service
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }
    public Guid ServiceCategoryId { get; private set; }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int DurationMinutes { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    private Service() { } // Utilisé par EF Core.

    public Service(Guid salonId, Guid serviceCategoryId, string name, string? description, decimal price, int durationMinutes)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        if (serviceCategoryId == Guid.Empty)
            throw new ArgumentException("La catégorie est obligatoire.", nameof(serviceCategoryId));

        Id = Guid.NewGuid();
        SalonId = salonId;
        ServiceCategoryId = serviceCategoryId;
        Name = NormalizeName(name);
        Description = NormalizeDescription(description);
        Price = ValidatePrice(price);
        DurationMinutes = ValidateDuration(durationMinutes);
        CreatedAt = DateTime.UtcNow;
    }


    public void UpdateInformation(string name, string? description, decimal price, int durationMinutes)
    {
        var normalizedName = NormalizeName(name);
        var normalizedDescription = NormalizeDescription(description);
        var validatedPrice = ValidatePrice(price);
        var validatedDuration = ValidateDuration(durationMinutes);

        Name = normalizedName;
        Description = normalizedDescription;
        Price = validatedPrice;
        DurationMinutes = validatedDuration;
    }


    // Changement de catégorie
    public void ChangeCategory(Guid newCategoryId)
    {
        if (newCategoryId == Guid.Empty)
            throw new ArgumentException(
                "La catégorie est obligatoire.", nameof(newCategoryId));

        ServiceCategoryId = newCategoryId;
    }

    // Désactivation
    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("Le service est déjà désactivée.");

        IsActive = false;
    }

    // Réactivation
    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException("Le service est déjà activée.");

        IsActive = true;
    }





    // Validation et normalisation du nom
    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom du service est obligatoire.", nameof(name));

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Le nom du service ne peut pas dépasser 100 caractères.", nameof(name));

        return name;
    }

    // Validation et normalisation de la description
    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return null;

        description = description.Trim();

        if (description.Length > 1000)
            throw new ArgumentException("La description ne peut pas dépasser 1000 caractères.", nameof(description));

        return description;
    }

    // Validation du prix
    private static decimal ValidatePrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentException("Le prix ne peut pas être négatif.", nameof(price));

        return price;
    }

    // Validation de la durée
    private static int ValidateDuration(int durationMinutes)
    {
        if (durationMinutes <= 0)
            throw new ArgumentException("La durée doit être supérieure à zéro.", nameof(durationMinutes));

        return durationMinutes;
    }
}
