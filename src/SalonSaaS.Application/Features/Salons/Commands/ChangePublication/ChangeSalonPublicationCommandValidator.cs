using FluentValidation;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangePublication;

public sealed class ChangeSalonPublicationCommandValidator : AbstractValidator<ChangeSalonPublicationCommand>
{
    public ChangeSalonPublicationCommandValidator()
    {
        RuleFor(x => x.IsPublished)
            .NotNull()
            .WithMessage("L'état de publication est obligatoire.");
    }
}