using FluentValidation;

namespace SalonSaaS.Application.Features.Salons.Commands.Update;

public sealed class UpdateSalonCommandValidator : AbstractValidator<UpdateSalonCommand>
{
    public UpdateSalonCommandValidator()
    {
        RuleFor(x => x.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Le nom du salon est obligatoire.")
            .MaximumLength(150)
            .WithMessage("Le nom du salon ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30)
            .WithMessage("Le numéro de téléphone ne peut pas dépasser 30 caractères.");

        RuleFor(x => x.Email)
            .MaximumLength(254)
            .WithMessage("L'adresse email ne peut pas dépasser 254 caractères.")
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("L'adresse email est invalide.");

        RuleFor(x => x.Address)
            .MaximumLength(300)
            .WithMessage("L'adresse ne peut pas dépasser 300 caractères.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("La description ne peut pas dépasser 1000 caractères.");
    }
}