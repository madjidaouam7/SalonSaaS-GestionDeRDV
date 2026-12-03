using FluentValidation;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Queries.GetEmployeeTimeOffs;

public class GetEmployeeTimeOffsQueryValidator : AbstractValidator<GetEmployeeTimeOffsQuery>
{
    public GetEmployeeTimeOffsQueryValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("L'employé est obligatoire.");
    }
}
