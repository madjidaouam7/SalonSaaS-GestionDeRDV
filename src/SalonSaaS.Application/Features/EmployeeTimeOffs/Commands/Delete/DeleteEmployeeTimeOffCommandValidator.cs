using FluentValidation;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Delete;

public class DeleteEmployeeTimeOffCommandValidator : AbstractValidator<DeleteEmployeeTimeOffCommand>
{
    public DeleteEmployeeTimeOffCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'absence est obligatoire.");

        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'employé est obligatoire.");
    }
}
