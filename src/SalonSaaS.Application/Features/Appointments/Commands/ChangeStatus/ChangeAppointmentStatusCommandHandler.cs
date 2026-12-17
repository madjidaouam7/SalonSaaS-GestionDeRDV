using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Appointments.Commands.ChangeStatus;

public sealed class ChangeAppointmentStatusCommandHandler : IRequestHandler<ChangeAppointmentStatusCommand, ChangeAppointmentStatusCommandResponse>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeAppointmentStatusCommandHandler(ISalonContextService salonContextService, IAppointmentRepository appointmentRepository, IUnitOfWork unitOfWork)
    {
        _salonContextService = salonContextService;
        _appointmentRepository = appointmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ChangeAppointmentStatusCommandResponse> Handle(ChangeAppointmentStatusCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue)
            throw new NotFoundException("Aucun salon n'est associé à votre compte.");

        var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId, salonId.Value, cancellationToken);

        if (appointment is null)
            throw new NotFoundException("Le rendez-vous demandé est introuvable.");

        if (appointment.Status != AppointmentStatus.Confirmed)
            throw new ConflictException("Seul un rendez-vous confirmé peut changer de statut.");

        switch (request.Status)
        {
            case AppointmentStatus.Completed:
                appointment.Complete();
                break;

            case AppointmentStatus.Cancelled:
                appointment.Cancel(request.CancellationReason);
                break;

            case AppointmentStatus.NoShow:
                appointment.MarkAsNoShow();
                break;

            default:
                throw new ConflictException("Le statut demandé n'est pas autorisé.");
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ChangeAppointmentStatusCommandResponse(
            appointment.Id,
            appointment.Status,
            appointment.CancellationReason,
            appointment.CancelledAt.HasValue
                ? SalonTimeZone.AsUtc(appointment.CancelledAt.Value)
                : null);
    }
}
