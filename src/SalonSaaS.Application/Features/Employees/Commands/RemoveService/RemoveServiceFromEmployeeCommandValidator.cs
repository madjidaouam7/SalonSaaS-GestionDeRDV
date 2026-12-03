using FluentValidation;

namespace SalonSaaS.Application.Features.Employees.Commands.RemoveService;

public class RemoveServiceFromEmployeeCommandValidator
    : AbstractValidator<RemoveServiceFromEmployeeCommand>
{
    public RemoveServiceFromEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'identifiant de l'employé est obligatoire.");

        RuleFor(x => x.ServiceId)
            .NotEmpty()
            .WithMessage("L'identifiant du service est obligatoire.");
    }
}