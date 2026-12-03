using MediatR;
using Microsoft.Extensions.Logging;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Create;

public class CreateEmployeeWorkingPeriodCommandHandler : IRequestHandler<CreateEmployeeWorkingPeriodCommand, CreateEmployeeWorkingPeriodResponse>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ISalonWorkingPeriodRepository _salonWorkingPeriodRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateEmployeeWorkingPeriodCommandHandler> _logger;

    public CreateEmployeeWorkingPeriodCommandHandler(IEmployeeRepository employeeRepository, ISalonWorkingPeriodRepository salonWorkingPeriodRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork, ILogger<CreateEmployeeWorkingPeriodCommandHandler> logger)
    {
        _employeeRepository = employeeRepository;
        _salonWorkingPeriodRepository = salonWorkingPeriodRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CreateEmployeeWorkingPeriodResponse> Handle(CreateEmployeeWorkingPeriodCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        var salonWorkingPeriods = await _salonWorkingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);
        var employeeWorkingPeriods = await _employeeWorkingPeriodRepository.GetAllAsync(
            salonId.Value,
            employee.Id,
            cancellationToken);

        var isWithinSalonHours = salonWorkingPeriods.Any(x =>
            x.DayOfWeek == request.DayOfWeek &&
            x.StartTime <= request.StartTime &&
            x.EndTime >= request.EndTime);

        if (!isWithinSalonHours)
        {
            LogConflict("outside-continuous-salon-opening-period", employee.Id, request.DayOfWeek,
                request.StartTime, request.EndTime, salonWorkingPeriods, employeeWorkingPeriods, null);
            throw new ConflictException("Cette période doit être entièrement comprise dans les horaires d'ouverture du salon.");
        }

        if (employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Default)
        {
            foreach (var existingPeriod in employeeWorkingPeriods)
                _employeeWorkingPeriodRepository.Delete(existingPeriod);

            foreach (var salonPeriod in salonWorkingPeriods
                .Where(period => period.DayOfWeek != request.DayOfWeek)
                .OrderBy(period => period.DayOfWeek)
                .ThenBy(period => period.StartTime))
            {
                await _employeeWorkingPeriodRepository.AddAsync(
                    new EmployeeWorkingPeriod(
                        salonId.Value,
                        employee.Id,
                        salonPeriod.DayOfWeek,
                        salonPeriod.StartTime,
                        salonPeriod.EndTime),
                    cancellationToken);
            }
        }
        else
        {
            var hasOverlap = await _employeeWorkingPeriodRepository.HasOverlapAsync(
                salonId.Value,
                request.EmployeeId,
                request.DayOfWeek,
                request.StartTime,
                request.EndTime,
                null,
                cancellationToken);

            if (hasOverlap)
            {
                LogConflict("overlaps-another-custom-employee-period", employee.Id, request.DayOfWeek,
                    request.StartTime, request.EndTime, salonWorkingPeriods, employeeWorkingPeriods, null);
                throw new ConflictException("Cette période chevauche un autre horaire de travail de cet employé.");
            }
        }

        var workingPeriod = new EmployeeWorkingPeriod(salonId.Value, request.EmployeeId, request.DayOfWeek, request.StartTime, request.EndTime);

        await _employeeWorkingPeriodRepository.AddAsync(workingPeriod, cancellationToken);

        if (employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Default)
            employee.UseCustomWorkingSchedule();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateEmployeeWorkingPeriodResponse(
            workingPeriod.Id,
            workingPeriod.EmployeeId,
            workingPeriod.DayOfWeek,
            workingPeriod.StartTime,
            workingPeriod.EndTime);
    }

    private void LogConflict(
        string condition,
        Guid employeeId,
        DayOfWeek dayOfWeek,
        TimeOnly requestedStart,
        TimeOnly requestedEnd,
        IReadOnlyCollection<SalonWorkingPeriod> salonPeriods,
        IReadOnlyCollection<EmployeeWorkingPeriod> employeePeriods,
        Guid? excludedPeriodId)
    {
        _logger.LogWarning(
            "Employee working schedule conflict {ConflictCondition}; EmployeeId {EmployeeId}; DayOfWeek {DayOfWeek}; RequestedStart {RequestedStart}; RequestedEnd {RequestedEnd}; SalonPeriods {SalonPeriods}; EmployeePeriods {EmployeePeriods}; ExcludedPeriodId {ExcludedPeriodId}",
            condition,
            employeeId,
            dayOfWeek,
            requestedStart.ToString("HH:mm:ss"),
            requestedEnd.ToString("HH:mm:ss"),
            string.Join(", ", salonPeriods
                .Where(period => period.DayOfWeek == dayOfWeek)
                .Select(period => $"{period.StartTime:HH\\:mm\\:ss}-{period.EndTime:HH\\:mm\\:ss}")),
            string.Join(", ", employeePeriods
                .Where(period => period.DayOfWeek == dayOfWeek)
                .Select(period => $"{period.Id}:{period.StartTime:HH\\:mm\\:ss}-{period.EndTime:HH\\:mm\\:ss}")),
            excludedPeriodId);
    }
}