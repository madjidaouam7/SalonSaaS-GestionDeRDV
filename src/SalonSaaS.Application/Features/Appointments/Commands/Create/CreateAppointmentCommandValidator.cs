using FluentValidation;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.Appointments.Commands.Create;

public sealed class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty()
            .WithMessage("Veuillez sélectionner un employé.");

        RuleFor(x => x.ServiceIds)
            .NotNull()
            .NotEmpty()
            .WithMessage("Veuillez sélectionner au moins une prestation.");

        RuleForEach(x => x.ServiceIds)
            .NotEmpty()
            .WithMessage("Une prestation sélectionnée est invalide.");

        RuleFor(x => x.ServiceIds)
            .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
            .WithMessage("Une prestation ne peut pas être sélectionnée plusieurs fois.");

        RuleFor(x => x.StartAt)
            .NotEmpty()
            .WithMessage("La date du rendez-vous est obligatoire.")
            .Must(startAt => startAt.Kind != DateTimeKind.Unspecified ||
                !SalonTimeZone.Zone.IsInvalidTime(startAt))
            .WithMessage("La date doit être en UTC ou correspondre à une heure locale valide du salon.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Le prénom est obligatoire.")
            .MaximumLength(100)
            .WithMessage("Le prénom ne doit pas dépasser 100 caractères.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Le nom est obligatoire.")
            .MaximumLength(100)
            .WithMessage("Le nom ne doit pas dépasser 100 caractères.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Le numéro de téléphone est obligatoire.")
            .MaximumLength(20)
            .WithMessage("Le numéro de téléphone ne doit pas dépasser 20 caractères.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("L'adresse e-mail est invalide.")
            .MaximumLength(254)
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("L'adresse e-mail ne doit pas dépasser 254 caractères.");

        RuleFor(x => x.Note)
            .MaximumLength(1000)
            .WithMessage("La note ne doit pas dépasser 1000 caractères.");
    }
}
