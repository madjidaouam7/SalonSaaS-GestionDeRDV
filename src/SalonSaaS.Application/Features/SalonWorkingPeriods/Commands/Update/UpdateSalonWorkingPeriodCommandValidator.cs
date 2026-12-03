using FluentValidation;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Update;

public class UpdateSalonWorkingPeriodCommandValidator : AbstractValidator<UpdateSalonWorkingPeriodCommand>
{
    public UpdateSalonWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la période est obligatoire.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum()
            .WithMessage("Le jour de la semaine est invalide.");

        RuleFor(x => x.StartTime)
            .Must((command, startTime) => startTime < command.EndTime)
            .WithMessage("L'heure de début doit être antérieure à l'heure de fin.");
    }
}