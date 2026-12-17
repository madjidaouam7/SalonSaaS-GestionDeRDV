using FluentValidation;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Update;

public class UpdateSalonClosureCommandValidator : AbstractValidator<UpdateSalonClosureCommand>
{
    public UpdateSalonClosureCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la fermeture est obligatoire.");

        RuleFor(x => x.StartDateTime)
            .NotEmpty()
            .WithMessage("La date et l'heure de début sont obligatoires.")
            .Must(startDateTime => startDateTime >= SalonTimeZone.Now)
            .WithMessage("La date et l'heure de début doivent être supérieures ou égales à la date et l'heure actuelles.");

        RuleFor(x => x.EndDateTime)
            .NotEmpty()
            .WithMessage("La date et l'heure de fin sont obligatoires.")
            .GreaterThan(x => x.StartDateTime)
            .WithMessage("La date et l'heure de fin doivent être postérieures au début.");

        RuleFor(x => x.Reason)
            .MaximumLength(300)
            .WithMessage("Le motif ne peut pas dépasser 300 caractères.");
    }
}