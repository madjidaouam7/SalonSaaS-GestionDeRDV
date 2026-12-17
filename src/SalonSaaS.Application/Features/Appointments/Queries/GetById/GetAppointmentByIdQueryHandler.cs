using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Features.Appointments.Queries.GetAll;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetById;

public sealed class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, GetAllAppointmentsQueryResponse>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAppointmentByIdQueryHandler(ISalonContextService salonContextService, IAppointmentRepository appointmentRepository)
    {
        _salonContextService = salonContextService;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<GetAllAppointmentsQueryResponse> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue)
            throw new NotFoundException("Aucun salon n'est associé à votre compte.");

        var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId, salonId.Value, cancellationToken);

        if (appointment is null)
            throw new NotFoundException("Le rendez-vous demandé est introuvable.");

        return new GetAllAppointmentsQueryResponse(
            appointment.Id,
            appointment.CustomerId,
            appointment.CustomerName,
            appointment.CustomerPhoneNumber,
            appointment.EmployeeId,
            appointment.EmployeeName,
            SalonTimeZone.AsUtc(appointment.StartAt),
            SalonTimeZone.AsUtc(appointment.EndAt),
            appointment.Status,
            appointment.InternalNote,
            appointment.CancellationReason,
            appointment.CancelledAt.HasValue
                ? SalonTimeZone.AsUtc(appointment.CancelledAt.Value)
                : null,
            appointment.TotalPrice,
            appointment.TotalDurationMinutes,
            appointment.Items.Select(item => new AppointmentItemResponse(
                item.ServiceId,
                item.ServiceName,
                item.ServicePrice,
                item.ServiceDurationMinutes
            )).ToList()
        );
    }
}