using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetAvailableSlots;
 
public sealed class GetAvailableAppointmentSlotsQueryHandler : IRequestHandler<GetAvailableAppointmentSlotsQuery, IReadOnlyCollection<AvailableAppointmentSlotResponse>>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IEmployeeServiceRepository _employeeServiceRepository;
    private readonly ISalonWorkingPeriodRepository _salonWorkingPeriodRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonClosureRepository _salonClosureRepository;
    private readonly IEmployeeTimeOffRepository _employeeTimeOffRepository;
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAvailableAppointmentSlotsQueryHandler(ISalonContextService salonContextService, IEmployeeRepository employeeRepository, IServiceRepository serviceRepository, IEmployeeServiceRepository employeeServiceRepository, ISalonWorkingPeriodRepository salonWorkingPeriodRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonClosureRepository salonClosureRepository, IEmployeeTimeOffRepository employeeTimeOffRepository, IAppointmentRepository appointmentRepository)
    {
        _salonContextService = salonContextService;
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _employeeServiceRepository = employeeServiceRepository;
        _salonWorkingPeriodRepository = salonWorkingPeriodRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonClosureRepository = salonClosureRepository;
        _employeeTimeOffRepository = employeeTimeOffRepository;
        _appointmentRepository = appointmentRepository;
    }

    public async Task<IReadOnlyCollection<AvailableAppointmentSlotResponse>> Handle(GetAvailableAppointmentSlotsQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue)
            throw new NotFoundException("Aucun salon correspondant à cette adresse n'a été trouvé.");

        if (request.EmployeeId == Guid.Empty)
            throw new ConflictException("L'employé sélectionné est invalide.");

        if (request.ServiceIds is null || request.ServiceIds.Count == 0)
            throw new ConflictException("Veuillez sélectionner au moins une prestation.");

        var nowInAlgeria = SalonTimeZone.Now;

        if (request.Date < DateOnly.FromDateTime(nowInAlgeria) || request.Date > DateOnly.FromDateTime(nowInAlgeria.AddMonths(1)))
            throw new ConflictException("La date sélectionnée doit être comprise entre aujourd'hui et un mois à l'avance.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null || !employee.IsActive)
            throw new NotFoundException("L'employé sélectionné est introuvable ou indisponible.");

        var requestedDayOfWeek = request.Date.DayOfWeek;

        var services = new List<Domain.Entities.Service>();

        foreach (var serviceId in request.ServiceIds.Distinct())
        {
            if (serviceId == Guid.Empty)
                throw new ConflictException("Une prestation sélectionnée est invalide.");

            var service = await _serviceRepository.GetByIdAsync(serviceId, salonId.Value, cancellationToken);

            if (service is null || !service.IsActive)
                throw new NotFoundException("Une des prestations sélectionnées est introuvable ou inactive.");

            var isAssigned = await _employeeServiceRepository.ExistsAsync(salonId.Value, employee.Id, service.Id, cancellationToken);

            if (!isAssigned)
                throw new ConflictException("Une des prestations sélectionnées n'est pas proposée par cet employé.");

            services.Add(service);
        }

        var totalDuration = services.Sum(service => service.DurationMinutes);

        var salonPeriods = await _salonWorkingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);
        var salonPeriodsForDay = salonPeriods
            .Where(period => period.DayOfWeek == requestedDayOfWeek)
            .Select(period => (period.StartTime, period.EndTime))
            .ToList();
        var employeeWorkingPeriods = new List<(TimeOnly StartTime, TimeOnly EndTime)>();

        if (!employee.IsDayOff(requestedDayOfWeek))
        {
            if (employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Default)
            {
                employeeWorkingPeriods.AddRange(salonPeriodsForDay);
            }
            else
            {
                var employeePeriods = await _employeeWorkingPeriodRepository.GetAllAsync(salonId.Value, employee.Id, cancellationToken);

                foreach (var employeePeriod in employeePeriods.Where(period => period.DayOfWeek == requestedDayOfWeek))
                {
                    foreach (var salonPeriod in salonPeriodsForDay)
                    {
                        var startTime = employeePeriod.StartTime > salonPeriod.StartTime
                            ? employeePeriod.StartTime
                            : salonPeriod.StartTime;

                        var endTime = employeePeriod.EndTime < salonPeriod.EndTime
                            ? employeePeriod.EndTime
                            : salonPeriod.EndTime;

                        if (startTime < endTime)
                            employeeWorkingPeriods.Add((startTime, endTime));
                    }
                }
            }
        }

        var closures = await _salonClosureRepository.GetAllAsync(salonId.Value, cancellationToken);
        var employeeTimeOffs = await _employeeTimeOffRepository.GetAllAsync(salonId.Value, employee.Id, cancellationToken);

        var localDate = DateTime.SpecifyKind(request.Date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);

        var slots = new List<AvailableAppointmentSlotResponse>();

        foreach (var period in salonPeriodsForDay)
        {
            var slotStartTime = period.StartTime;

            while (slotStartTime < period.EndTime)
            {
                var localStartAt = localDate.Add(slotStartTime.ToTimeSpan());
                if (SalonTimeZone.Zone.IsInvalidTime(localStartAt))
                {
                    slotStartTime = slotStartTime.AddMinutes(30);
                    continue;
                }

                var fitsSalonPeriod = false;
                var fitsEmployeePeriod = false;

                if (localStartAt <= nowInAlgeria.AddMonths(1))
                {
                    var utcStartAt = SalonTimeZone.ToUtc(localStartAt);
                    var utcEndAt = utcStartAt.AddMinutes(totalDuration);
                    var localEndAt = SalonTimeZone.ToSalonTime(utcEndAt);
                    var endTime = TimeOnly.FromDateTime(localEndAt);
                    fitsSalonPeriod = localEndAt.Date == localStartAt.Date && endTime <= period.EndTime;
                    fitsEmployeePeriod = employeeWorkingPeriods.Any(workingPeriod =>
                        slotStartTime >= workingPeriod.StartTime &&
                        endTime <= workingPeriod.EndTime);
                    var isWithinBookingWindow = localStartAt >= nowInAlgeria.AddMinutes(30);

                    var isSalonClosed = closures.Any(closure =>
                        closure.StartDateTime < localEndAt &&
                        localStartAt < closure.EndDateTime);

                    var isEmployeeAbsent = employeeTimeOffs.Any(timeOff =>
                        timeOff.StartDateTime < localEndAt &&
                        localStartAt < timeOff.EndDateTime);

                    var hasAppointmentOverlap = false;
                    if (isWithinBookingWindow &&
                        fitsSalonPeriod &&
                        fitsEmployeePeriod &&
                        !isSalonClosed &&
                        !isEmployeeAbsent)
                    {
                        hasAppointmentOverlap = await _appointmentRepository.HasOverlapAsync(
                            salonId.Value,
                            employee.Id,
                            utcStartAt,
                            utcEndAt,
                            null,
                            cancellationToken);
                    }

                    var isAvailable = isWithinBookingWindow &&
                        fitsSalonPeriod &&
                        fitsEmployeePeriod &&
                        !isSalonClosed &&
                        !isEmployeeAbsent &&
                        !hasAppointmentOverlap;

                    slots.Add(new AvailableAppointmentSlotResponse(
                        utcStartAt,
                        utcEndAt,
                        isAvailable));
                }

                slotStartTime = slotStartTime.AddMinutes(30);
            }
        }

        return slots
            .GroupBy(slot => slot.StartAt)
            .Select(group => group.First())
            .OrderBy(slot => slot.StartAt)
            .ToList();
    }
}