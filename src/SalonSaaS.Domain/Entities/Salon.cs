using System.Text.RegularExpressions;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Domain.Entities;

/// <summary>
/// Aggregate Root représentant un établissement.
/// </summary>
public class Salon
{
    public Guid Id { get; private set; }

    public string OwnerId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public string? Description { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public bool IsPublished { get; private set; } = false;
    public DateTime CreatedAt { get; private set; } 
    public SalonStatus Status { get; private set; } = SalonStatus.Active;
    public bool CanAcceptOnlineBookings => Status == SalonStatus.Active && IsPublished;
    public SetupAssistantStatus SetupAssistantStatus { get; private set; } = SetupAssistantStatus.NotStarted;
    public SetupAssistantStep? CurrentSetupStep { get; private set; }
    public DateTime? SetupCompletedAt { get; private set; }
    public bool IsSetupDeferred { get; private set; } = false;

    private Salon() { }    // Utilisé par EF Core.



    // Création d'un nouveau salon
    public Salon(string ownerId, string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(ownerId))
            throw new ArgumentException("Le propriétaire est obligatoire.", nameof(ownerId));

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = NormalizeName(name);
        Slug = NormalizeSlug(slug);
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateContactInformation(string? phoneNumber, string? email, string? address, string? description)
    {
        var normalizedPhone = NormalizeOptional(phoneNumber, 30, nameof(phoneNumber));
        var normalizedEmail = NormalizeOptional(email, 254, nameof(email));
        var normalizedAddress = NormalizeOptional(address, 300, nameof(address));
        var normalizedDescription = NormalizeOptional(description, 1000, nameof(description));

        PhoneNumber = normalizedPhone;
        Email = normalizedEmail;
        Address = normalizedAddress;
        Description = normalizedDescription;
    }

    // Modification du nom
    public void Rename(string newName)
    {
        Name = NormalizeName(newName);
    }

    // Modification de l'identifiant URL
    public void ChangeSlug(string newSlug)
    {
        Slug = NormalizeSlug(newSlug);
    }

    public void StartSetupAssistant(SetupAssistantStep initialStep)
    {
        ValidateSetupAssistantStep(initialStep);

        if (SetupAssistantStatus != SetupAssistantStatus.NotStarted)
            throw new InvalidOperationException("L'assistant de configuration a déjà commencé.");

        SetupAssistantStatus = SetupAssistantStatus.InProgress;
        CurrentSetupStep = initialStep;
        SetupCompletedAt = null;
        IsSetupDeferred = false;
    }

    public void ChangeSetupAssistantStep(SetupAssistantStep step)
    {
        ValidateSetupAssistantStep(step);

        if (SetupAssistantStatus != SetupAssistantStatus.InProgress)
            throw new InvalidOperationException("L'assistant de configuration n'est pas en cours.");

        CurrentSetupStep = step;
    }

    public void DeferSetupAssistant()
    {
        if (SetupAssistantStatus == SetupAssistantStatus.NotStarted)
            throw new InvalidOperationException("L'assistant de configuration n'a pas encore commencé.");

        if (SetupAssistantStatus == SetupAssistantStatus.Completed)
            throw new InvalidOperationException("La configuration du salon est déjà terminée.");

        IsSetupDeferred = true;
    }

    public void ResumeSetupAssistant()
    {
        if (SetupAssistantStatus != SetupAssistantStatus.InProgress || !IsSetupDeferred)
            throw new InvalidOperationException("L'assistant de configuration n'a pas été reporté.");

        IsSetupDeferred = false;
    }

    public void CompleteSetupAssistant()
    {
        if (SetupAssistantStatus != SetupAssistantStatus.InProgress ||
            CurrentSetupStep != SetupAssistantStep.Summary)
            throw new InvalidOperationException("L'assistant de configuration n'est pas prêt à être terminé.");

        SetupAssistantStatus = SetupAssistantStatus.Completed;
        CurrentSetupStep = null;
        SetupCompletedAt = DateTime.UtcNow;
        IsSetupDeferred = false;
    }


    public void Publish()
    {
        if (Status != SalonStatus.Active)
            throw new InvalidOperationException("Seul un salon actif peut être publié.");

        IsPublished = true;
    }

    public void Unpublish()
    {
        IsPublished = false;
    }

    public void Suspend()
    {
        if (Status != SalonStatus.Active)
            throw new InvalidOperationException("Seul un salon actif peut être suspendu.");

        Status = SalonStatus.Suspended;
    }

    public void Reactivate()
    {
        if (Status != SalonStatus.Suspended)
            throw new InvalidOperationException("Seul un salon suspendu peut être réactivé.");

        Status = SalonStatus.Active;
    }

    public void Close()
    {
        if (Status == SalonStatus.Closed)
            throw new InvalidOperationException("Ce salon est déjà fermé.");

        Status = SalonStatus.Closed;
    }


    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom du salon est obligatoire.", nameof(name));

        name = name.Trim();

        if (name.Length > 150)
            throw new ArgumentException("Le nom ne peut pas dépasser 150 caractères.", nameof(name));

        return name;
    }

    private static string NormalizeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Le slug est obligatoire.", nameof(slug));

        slug = slug.Trim().ToLowerInvariant();

        if (slug.Length > 100)
            throw new ArgumentException("Le slug ne peut pas dépasser 100 caractères.", nameof(slug));

        if (!Regex.IsMatch(slug, @"^[a-z0-9]+(?:-[a-z0-9]+)*$"))
            throw new ArgumentException("Le slug doit contenir uniquement des lettres minuscules, des chiffres et des tirets.", nameof(slug));

        return slug;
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

    private static void ValidateSetupAssistantStep(SetupAssistantStep step)
    {
        if (!Enum.IsDefined(step))
            throw new ArgumentException("L'étape de configuration est invalide.", nameof(step));
    }
}
