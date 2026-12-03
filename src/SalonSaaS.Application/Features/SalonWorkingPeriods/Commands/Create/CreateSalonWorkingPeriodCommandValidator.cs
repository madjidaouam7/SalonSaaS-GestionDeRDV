using FluentValidation;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Create;

public sealed class CreateSalonWorkingPeriodCommandValidator : AbstractValidator<CreateSalonWorkingPeriodCommand>
{
    public CreateSalonWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.DaysOfWeek)
            .NotNull()
            .WithMessage("Veuillez sélectionner au moins un jour.")
            .NotEmpty()
            .WithMessage("Veuillez sélectionner au moins un jour.");

        RuleForEach(x => x.DaysOfWeek)
            .IsInEnum()
            .WithMessage("Un des jours sélectionnés est invalide.");

        RuleFor(x => x.DaysOfWeek)
            .Must(days => days == null || days.Distinct().Count() == days.Count)
            .WithMessage("Un même jour ne peut pas être sélectionné plusieurs fois.");

        RuleFor(x => x.StartTime)
            .Must((command, startTime) => startTime < command.EndTime)
            .WithMessage("L'heure de début doit être antérieure à l'heure de fin.");
    }
}