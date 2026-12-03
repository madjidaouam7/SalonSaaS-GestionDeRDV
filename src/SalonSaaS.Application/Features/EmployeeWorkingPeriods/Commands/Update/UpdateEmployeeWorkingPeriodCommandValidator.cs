using FluentValidation;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Update;

public class UpdateEmployeeWorkingPeriodCommandValidator : AbstractValidator<UpdateEmployeeWorkingPeriodCommand>
{
    public UpdateEmployeeWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la période de travail est obligatoire.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum()
            .WithMessage("Le jour de la semaine est invalide.");

        RuleFor(x => x.EndTime)
            .Must((command, endTime) => endTime > command.StartTime)
            .WithMessage("L'heure de fin doit être postérieure à l'heure de début.");
    }
}