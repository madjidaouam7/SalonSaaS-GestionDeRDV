using FluentValidation;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Create;

public class CreateEmployeeWorkingPeriodCommandValidator : AbstractValidator<CreateEmployeeWorkingPeriodCommand>
{
    public CreateEmployeeWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'identifiant de l'employé est obligatoire.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum()
            .WithMessage("Le jour de la semaine est invalide.");

        RuleFor(x => x.EndTime)
            .Must((command, endTime) => endTime > command.StartTime)
            .WithMessage("L'heure de fin doit être postérieure à l'heure de début.");
    }
}