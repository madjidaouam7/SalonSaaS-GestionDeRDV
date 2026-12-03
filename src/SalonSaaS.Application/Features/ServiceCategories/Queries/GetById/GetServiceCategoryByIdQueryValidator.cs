using FluentValidation;

namespace SalonSaaS.Application.Features.ServiceCategories.Queries.GetById;

public sealed class GetServiceCategoryByIdQueryValidator : AbstractValidator<GetServiceCategoryByIdQuery>
{
    public GetServiceCategoryByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la catégorie est obligatoire.");
    }
}
