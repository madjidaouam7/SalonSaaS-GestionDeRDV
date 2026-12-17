using FluentValidation;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Create;

public class CreateSalonClosureCommandValidator : AbstractValidator<CreateSalonClosureCommand>
{
    public CreateSalonClosureCommandValidator()
    {
        RuleFor(x => x.StartDateTime)
            .NotEmpty()
            .WithMessage("La date de début est obligatoire.")
            .Must(startDateTime => startDateTime >= SalonTimeZone.Now)
            .WithMessage("La date et l'heure de début doivent être supérieures ou égales à la date et l'heure actuelles.");

        RuleFor(x => x.EndDateTime)
            .NotEmpty()
            .WithMessage("La date de fin est obligatoire.")
            .Must((command, endDateTime) => endDateTime > command.StartDateTime)
            .WithMessage("La date de fin doit être postérieure à la date de début.");

        RuleFor(x => x.Reason)
            .MaximumLength(300)
            .WithMessage("Le motif ne peut pas dépasser 300 caractères.");
    }
}