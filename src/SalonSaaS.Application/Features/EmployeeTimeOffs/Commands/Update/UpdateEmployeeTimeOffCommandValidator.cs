using FluentValidation;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Update;

public class UpdateEmployeeTimeOffCommandValidator : AbstractValidator<UpdateEmployeeTimeOffCommand>
{
    public UpdateEmployeeTimeOffCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("L'absence est obligatoire.");

        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("L'employé est obligatoire.");

        RuleFor(x => x.StartDateTime)
            .NotEmpty().WithMessage("La date de début est obligatoire.")
            .Must(startDateTime => startDateTime >= SalonTimeZone.Now)
            .WithMessage("La date de début ne peut pas être dans le passé.");

        RuleFor(x => x.EndDateTime)
            .NotEmpty().WithMessage("La date de fin est obligatoire.")
            .GreaterThan(x => x.StartDateTime)
            .WithMessage("La date de fin doit être postérieure à la date de début.");

        RuleFor(x => x.Reason)
            .MaximumLength(300)
            .WithMessage("La raison ne peut pas dépasser 300 caractères.");
    }
}
