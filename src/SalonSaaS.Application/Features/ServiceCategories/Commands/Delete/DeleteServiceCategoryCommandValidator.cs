using FluentValidation;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Delete;

public sealed class DeleteServiceCategoryCommandValidator : AbstractValidator<DeleteServiceCategoryCommand>
{
    public DeleteServiceCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la catégorie est obligatoire.");
    }
}