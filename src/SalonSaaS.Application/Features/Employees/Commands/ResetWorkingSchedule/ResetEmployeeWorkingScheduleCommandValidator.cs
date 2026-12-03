using FluentValidation;

namespace SalonSaaS.Application.Features.Employees.Commands.ResetWorkingSchedule;

public sealed class ResetEmployeeWorkingScheduleCommandValidator : AbstractValidator<ResetEmployeeWorkingScheduleCommand>
{
    public ResetEmployeeWorkingScheduleCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'identifiant de l'employé est obligatoire.");
    }
}