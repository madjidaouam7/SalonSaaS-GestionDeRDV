using FluentValidation;

namespace SalonSaaS.Application.Features.Services.Commands.Update;

public sealed class UpdateServiceCommandValidator
    : AbstractValidator<UpdateServiceCommand>
{
    public UpdateServiceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant du service est obligatoire.");

        RuleFor(x => x.ServiceCategoryId)
            .NotEmpty()
            .WithMessage("La catégorie est obligatoire.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Le nom du service est obligatoire.")
            .MaximumLength(100)
            .WithMessage("Le nom du service ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("La description ne peut pas dépasser 1000 caractères.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Le prix ne peut pas être négatif.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .WithMessage("La durée doit être supérieure à zéro.");
    }
}