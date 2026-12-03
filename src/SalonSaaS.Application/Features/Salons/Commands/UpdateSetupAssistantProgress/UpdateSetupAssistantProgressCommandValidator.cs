using FluentValidation;

namespace SalonSaaS.Application.Features.Salons.Commands.UpdateSetupAssistantProgress;

public sealed class UpdateSetupAssistantProgressCommandValidator
    : AbstractValidator<UpdateSetupAssistantProgressCommand>
{
    public UpdateSetupAssistantProgressCommandValidator()
    {
        RuleFor(x => x.Action)
            .IsInEnum()
            .WithMessage("L'action de configuration est invalide.");

        RuleFor(x => x.Step)
            .NotNull()
            .When(x => x.Action == SetupAssistantProgressAction.ChangeStep)
            .WithMessage("L'étape de configuration est obligatoire.");

        RuleFor(x => x.Step)
            .Must(step => step.HasValue && Enum.IsDefined(step.Value))
            .When(x => x.Action == SetupAssistantProgressAction.ChangeStep && x.Step.HasValue)
            .WithMessage("L'étape de configuration est invalide.");

        RuleFor(x => x.Step)
            .Null()
            .When(x => x.Action != SetupAssistantProgressAction.ChangeStep)
            .WithMessage("L'étape ne peut être renseignée que pour le changement d'étape.");
    }
}
