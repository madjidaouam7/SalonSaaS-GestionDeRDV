using FluentValidation;

namespace SalonSaaS.Application.Features.Customers.Commands.Update;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Le client est obligatoire.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Le prénom du client est obligatoire.")
            .MaximumLength(150)
            .WithMessage("Le prénom ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Le nom du client est obligatoire.")
            .MaximumLength(150)
            .WithMessage("Le nom ne peut pas dépasser 150 caractères.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Le numéro du client est obligatoire.")
            .MaximumLength(20)
            .WithMessage("Le numéro ne peut pas dépasser 20 caractères.");

        RuleFor(x => x.Email)
            .MaximumLength(254)
            .WithMessage("L'adresse email ne peut pas dépasser 254 caractères.")
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("L'adresse email est invalide.");

        RuleFor(x => x.Note)
            .MaximumLength(1000)
            .WithMessage("La note ne peut pas dépasser 1000 caractères.");
    }
}
