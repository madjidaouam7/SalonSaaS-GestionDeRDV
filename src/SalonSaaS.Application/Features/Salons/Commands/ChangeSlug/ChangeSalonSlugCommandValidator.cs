using FluentValidation;
using System.Text.RegularExpressions;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangeSlug;

public sealed class ChangeSalonSlugCommandValidator : AbstractValidator<ChangeSalonSlugCommand>
{
    public ChangeSalonSlugCommandValidator()
    {
        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Le sous-domaine est obligatoire.")
            .MaximumLength(100)
            .WithMessage("Le sous-domaine ne peut pas dépasser 100 caractères.")
            .Must(slug => string.IsNullOrWhiteSpace(slug) || Regex.IsMatch(slug.Trim().ToLowerInvariant(), @"^[a-z0-9]+(?:-[a-z0-9]+)*$"))
            .WithMessage("Le sous-domaine doit contenir uniquement des lettres minuscules, des chiffres et des tirets.");
    }
}