using FluentValidation;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.ChangeStatus;

public sealed class ChangeServiceCategoryStatusCommandValidator
    : AbstractValidator<ChangeServiceCategoryStatusCommand>
{
    public ChangeServiceCategoryStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la catégorie est obligatoire.");
    }
}