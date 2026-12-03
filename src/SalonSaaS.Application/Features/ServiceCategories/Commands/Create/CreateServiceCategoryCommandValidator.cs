using FluentValidation;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Create;

public sealed class CreateServiceCategoryCommandValidator
    : AbstractValidator<CreateServiceCategoryCommand>
{
    public CreateServiceCategoryCommandValidator()
    {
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
