using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetAll;

public sealed class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, IReadOnlyCollection<GetAllAppointmentsQueryResponse>>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAllAppointmentsQueryHandler(ISalonContextService salonContextService, IAppointmentRepository appointmentRepository)
    {
        _salonContextService = salonContextService;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<IReadOnlyCollection<GetAllAppointmentsQueryResponse>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue)
            throw new NotFoundException("Aucun salon n'est associé à votre compte.");

        var appointments = await _appointmentRepository.GetAllAsync(salonId.Value, request.StartAt, request.EndAt, request.EmployeeId, request.CustomerId, request.Status, cancellationToken);

        return appointments.Select(appointment => new GetAllAppointmentsQueryResponse(
            appointment.Id,
            appointment.CustomerId,
            appointment.CustomerName,
            appointment.CustomerPhoneNumber,
            appointment.EmployeeId,
            appointment.EmployeeName,
            appointment.StartAt,
            appointment.EndAt,
            appointment.Status,
            appointment.InternalNote,
            appointment.CancellationReason,
            appointment.CancelledAt,
            appointment.TotalPrice,
            appointment.TotalDurationMinutes,
            appointment.Items.Select(item => new AppointmentItemResponse(
                item.ServiceId,
                item.ServiceName,
                item.ServicePrice,
                item.ServiceDurationMinutes
            )).ToList()
        )).ToList();
    }
}