using FluentValidation;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Employees.Commands.Create;

public sealed class CreateEmployeeCommandValidator
    : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Le prénom de l'employé est obligatoire.")
            .MaximumLength(150)
            .WithMessage("Le prénom ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.LastName)
            .MaximumLength(150)
            .WithMessage("Le nom ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30)
            .WithMessage("Le numéro de téléphone ne peut pas dépasser 30 caractères.");

        RuleFor(x => x.Email)
            .MaximumLength(254)
            .WithMessage("L'adresse e-mail ne peut pas dépasser 254 caractères.")
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("L'adresse e-mail est invalide.");

        RuleFor(x => x.PhotoUrl)
            .MaximumLength(300)
            .WithMessage("L'URL de la photo ne peut pas dépasser 300 caractères.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("La description ne peut pas dépasser 1000 caractères.");

        RuleFor(x => x.WorkingScheduleMode)
            .IsInEnum()
            .WithMessage("Le mode de travail sélectionné est invalide.");
    }
}
