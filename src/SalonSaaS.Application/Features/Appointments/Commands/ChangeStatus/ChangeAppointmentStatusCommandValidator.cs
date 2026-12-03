
using FluentValidation;
using SalonSaaS.Domain.Enums;
namespace SalonSaaS.Application.Features.Appointments.Commands.ChangeStatus;

public sealed class ChangeAppointmentStatusCommandValidator : AbstractValidator<ChangeAppointmentStatusCommand>
{
    public ChangeAppointmentStatusCommandValidator()
    {
        RuleFor(x => x.AppointmentId)
            .NotEmpty()
            .WithMessage("Le rendez-vous est obligatoire.");

        RuleFor(x => x.Status)
            .Must(status =>
                status == AppointmentStatus.Completed ||
                status == AppointmentStatus.Cancelled ||
                status == AppointmentStatus.NoShow)
            .WithMessage("Le statut demandé est invalide.");

        RuleFor(x => x.CancellationReason)
            .MaximumLength(300)
            .WithMessage("Le motif d'annulation ne doit pas dépasser 300 caractères.");
    }
}
