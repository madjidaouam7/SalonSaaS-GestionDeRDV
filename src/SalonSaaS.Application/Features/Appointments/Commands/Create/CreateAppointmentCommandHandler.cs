using MediatR;
using Microsoft.Extensions.Logging;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Appointments.Commands.Create;

public sealed class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, CreateAppointmentCommandResponse>
{
    private readonly ISalonContextService _salonContextService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IEmployeeServiceRepository _employeeServiceRepository;
    private readonly ISalonWorkingPeriodRepository _salonWorkingPeriodRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonClosureRepository _salonClosureRepository;
    private readonly IEmployeeTimeOffRepository _employeeTimeOffRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IEmailNotificationRepository _emailNotificationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateAppointmentCommandHandler> _logger;

    public CreateAppointmentCommandHandler(ISalonContextService salonContextService, ICurrentUserService currentUserService, IEmployeeRepository employeeRepository, IServiceRepository serviceRepository, IEmployeeServiceRepository employeeServiceRepository, ISalonWorkingPeriodRepository salonWorkingPeriodRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonClosureRepository salonClosureRepository, IEmployeeTimeOffRepository employeeTimeOffRepository, IAppointmentRepository appointmentRepository, ICustomerRepository customerRepository, IEmailNotificationRepository emailNotificationRepository, IUnitOfWork unitOfWork, ILogger<CreateAppointmentCommandHandler> logger)
    {
        _salonContextService = salonContextService;
        _currentUserService = currentUserService;
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _employeeServiceRepository = employeeServiceRepository;
        _salonWorkingPeriodRepository = salonWorkingPeriodRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonClosureRepository = salonClosureRepository;
        _employeeTimeOffRepository = employeeTimeOffRepository;
        _appointmentRepository = appointmentRepository;
        _customerRepository = customerRepository;
        _emailNotificationRepository = emailNotificationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CreateAppointmentCommandResponse> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        if (request.IsPublic && _currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Cette réservation publique ne peut pas être effectuée depuis une session authentifiée.");

        if (!request.IsPublic && !_currentUserService.IsAuthenticated)
            throw new UnauthorizedAccessException("Vous devez être connecté pour créer un rendez-vous.");

        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon correspondant à cette adresse n'a été trouvé.");

        if (request.IsPublic && !salon.CanAcceptOnlineBookings)
            throw new ConflictException("Ce salon n'accepte pas actuellement les réservations en ligne.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salon.Id, cancellationToken);

        if (employee is null || !employee.IsActive)
            throw new NotFoundException("L'employé sélectionné n'existe pas ou n'est plus disponible.");

        var services = new List<Service>();

        foreach (var serviceId in request.ServiceIds.Distinct())
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId, salon.Id, cancellationToken);

            if (service is null || !service.IsActive)
                throw new NotFoundException("Une des prestations sélectionnées n'existe pas ou n'est plus disponible.");

            var isAssigned = await _employeeServiceRepository.ExistsAsync(salon.Id, employee.Id, service.Id, cancellationToken);

            if (!isAssigned)
                throw new ConflictException($"La prestation « {service.Name} » n'est pas proposée par cet employé.");

            services.Add(service);
        }

        if (services.Count == 0)
            throw new ConflictException("Veuillez sélectionner au moins une prestation.");

        var totalDuration = services.Sum(x => x.DurationMinutes);

        var utcStartAt = SalonTimeZone.ToUtc(request.StartAt);
        var localStartAt = request.StartAt.Kind == DateTimeKind.Unspecified
            ? request.StartAt
            : SalonTimeZone.ToSalonTime(utcStartAt);
        var utcEndAt = utcStartAt.AddMinutes(totalDuration);
        var localEndAt = SalonTimeZone.ToSalonTime(utcEndAt);
        var nowInAlgeria = SalonTimeZone.Now;

        if (localStartAt < nowInAlgeria.AddMinutes(30))
            throw new ConflictException("Le rendez-vous doit être réservé au moins 30 minutes à l'avance.");

        if (localStartAt > nowInAlgeria.AddMonths(1))
            throw new ConflictException("Les réservations sont limitées à un mois à l'avance.");

        var salonPeriods = await _salonWorkingPeriodRepository.GetAllAsync(salon.Id, cancellationToken);

        var dayOfWeek = localStartAt.DayOfWeek;
        var startTime = TimeOnly.FromDateTime(localStartAt);
        var endTime = TimeOnly.FromDateTime(localEndAt);

        if (localEndAt.Date != localStartAt.Date)
            throw new ConflictException("Le créneau sélectionné se situe en dehors des horaires d'ouverture du salon.");

        if (employee.IsDayOff(dayOfWeek))
            throw new ConflictException("L'employé ne travaille pas ce jour-là.");

        var isWithinSalonHours = salonPeriods.Any(period =>
            period.DayOfWeek == dayOfWeek &&
            startTime >= period.StartTime &&
            endTime <= period.EndTime);

        if (!isWithinSalonHours)
            throw new ConflictException("Le créneau sélectionné se situe en dehors des horaires d'ouverture du salon.");

        if (employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Custom)
        {
            var employeePeriods = await _employeeWorkingPeriodRepository.GetAllAsync(salon.Id, employee.Id, cancellationToken);

            var isWithinEmployeeHours = employeePeriods.Any(period =>
                period.DayOfWeek == dayOfWeek &&
                startTime >= period.StartTime &&
                endTime <= period.EndTime);

            if (!isWithinEmployeeHours)
                throw new ConflictException("L'employé ne travaille pas pendant le créneau sélectionné.");
        }

        var closures = await _salonClosureRepository.GetAllAsync(salon.Id, cancellationToken);

        if (closures.Any(closure =>
            closure.StartDateTime < localEndAt &&
            localStartAt < closure.EndDateTime))
        {
            throw new ConflictException("Le salon est fermé pendant le créneau sélectionné.");
        }

        var employeeTimeOffs = await _employeeTimeOffRepository.GetAllAsync(salon.Id, employee.Id, cancellationToken);

        if (employeeTimeOffs.Any(timeOff =>
            timeOff.StartDateTime < localEndAt &&
            localStartAt < timeOff.EndDateTime))
        {
            throw new ConflictException("L'employé est absent pendant le créneau sélectionné.");
        }

        var hasAppointmentOverlap = await _appointmentRepository.HasOverlapAsync(salon.Id, employee.Id, utcStartAt, utcEndAt, null, cancellationToken);

        if (hasAppointmentOverlap)
            throw new ConflictException("Ce créneau n'est plus disponible. Veuillez en choisir un autre.");

        var customer = await _customerRepository.GetByPhoneNumberAsync(salon.Id, request.PhoneNumber, cancellationToken);

        var customerName = $"{request.FirstName.Trim()} {request.LastName.Trim()}";
        var employeeName = $"{employee.FirstName} {employee.LastName}".Trim();

        if (customer is null)
        {
            customer = new Customer(salon.Id, request.FirstName, request.LastName, request.PhoneNumber, request.Email);

            await _customerRepository.AddAsync(customer, cancellationToken);
        }
        else
        {
            customer.UpdateInformation(request.FirstName, request.LastName, request.PhoneNumber, request.Email, customer.Note);
        }

        var appointment = new Appointment(salon.Id, customer.Id, employee.Id, employeeName, customerName, customer.PhoneNumber, customer.Email, utcStartAt);

        var appointmentItems = services.Select(service =>
            new AppointmentItem(
                salon.Id,
                appointment.Id,
                service.Id,
                service.Name,
                service.Price,
                service.DurationMinutes));

        appointment.AddItems(appointmentItems);
        appointment.UpdateInternalNote(request.Note);

        var notificationCreatedAtUtc = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(appointment.CustomerEmail))
        {
            await _emailNotificationRepository.AddAsync(
                new EmailNotification(
                    salon.Id,
                    appointment.Id,
                    EmailNotificationType.BookingConfirmation,
                    appointment.CustomerEmail,
                    "Confirmation de votre rendez-vous",
                    notificationCreatedAtUtc),
                cancellationToken);

            if (appointment.StartAt >= notificationCreatedAtUtc.AddMinutes(90))
            {
                await _emailNotificationRepository.AddAsync(
                    new EmailNotification(
                        salon.Id,
                        appointment.Id,
                        EmailNotificationType.AppointmentReminder,
                        appointment.CustomerEmail,
                        "Rappel de votre rendez-vous",
                        appointment.StartAt.AddHours(-1)),
                    cancellationToken);
            }
        }

        if (string.IsNullOrWhiteSpace(salon.Email))
        {
            _logger.LogWarning(
                "Aucune adresse e-mail de contact n'est configurée pour le salon {SalonId}.",
                salon.Id);
        }
        else
        {
            await _emailNotificationRepository.AddAsync(
                new EmailNotification(
                    salon.Id,
                    appointment.Id,
                    EmailNotificationType.SalonOwnerBookingNotification,
                    salon.Email,
                    "Nouveau rendez-vous confirmé",
                    notificationCreatedAtUtc),
                cancellationToken);
        }

        await _appointmentRepository.AddAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateAppointmentCommandResponse(
            appointment.Id,
            employeeName,
            customerName,
            customer.PhoneNumber,
            SalonTimeZone.AsUtc(appointment.StartAt),
            SalonTimeZone.AsUtc(appointment.EndAt),
            appointment.TotalPrice,
            appointment.TotalDurationMinutes,
            appointment.Status.ToString());
    }
}
