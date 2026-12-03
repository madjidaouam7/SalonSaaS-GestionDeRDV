namespace SalonSaaS.Domain.Entities;

public class ServiceCategory
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }

    public string Name { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private ServiceCategory() { } // Utilisé par EF Core.

    // Création d'une catégorie
    public ServiceCategory(Guid salonId, string name, int displayOrder)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        Id = Guid.NewGuid();
        SalonId = salonId;
        Name = NormalizeName(name);
        DisplayOrder = ValidateDisplayOrder(displayOrder);
    }

    // Modification du nom
    public void Rename(string newName)
    {
        Name = NormalizeName(newName);
    }

    // Modification de l'ordre d'affichage
    public void ChangeDisplayOrder(int newDisplayOrder)
    {
        DisplayOrder = ValidateDisplayOrder(newDisplayOrder);
    }

    // Désactivation
    public void DeactivateCategory()
    {
        if (!IsActive)
            throw new InvalidOperationException("La catégorie est déjà désactivée.");

        IsActive = false;
    }

    // Réactivation
    public void ActivateCategory()
    {
        if (IsActive)
            throw new InvalidOperationException("La catégorie est déjà activée.");

        IsActive = true;
    }

    // Validation et normalisation du nom
    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom de la catégorie est obligatoire.", nameof(name));

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException("Le nom de la catégorie ne peut pas dépasser 100 caractères.", nameof(name));

        return name;
    }

    // Validation de l'ordre d'affichage
    private static int ValidateDisplayOrder(int displayOrder)
    {
        if (displayOrder < 0)
            throw new ArgumentException("L'ordre d'affichage ne peut pas être négatif.", nameof(displayOrder));

        return displayOrder;
    }
}
