using FluentValidation;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Update;

public sealed class UpdateServiceCategoryCommandValidator
    : AbstractValidator<UpdateServiceCategoryCommand>
{
    public UpdateServiceCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la catégorie est obligatoire.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Le nom de la catégorie est obligatoire.")
            .MaximumLength(100)
            .WithMessage("Le nom de la catégorie ne peut pas dépasser 100 caractères.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("L'ordre d'affichage ne peut pas être négatif.");
    }
}