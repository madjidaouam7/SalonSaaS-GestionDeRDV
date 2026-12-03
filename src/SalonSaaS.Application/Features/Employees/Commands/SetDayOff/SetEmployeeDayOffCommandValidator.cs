using FluentValidation;

namespace SalonSaaS.Application.Features.Employees.Commands.SetDayOff;

public sealed class SetEmployeeDayOffCommandValidator : AbstractValidator<SetEmployeeDayOffCommand>
{
    public SetEmployeeDayOffCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'identifiant de l'employé est obligatoire.");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum()
            .WithMessage("Le jour de la semaine est invalide.");
    }
}
