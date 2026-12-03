using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Employees.Commands.Create;

public sealed class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, CreateEmployeeCommandResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeServiceRepository _employeeServiceRepository;
    private readonly ISalonWorkingPeriodRepository _salonWorkingPeriodRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeCommandHandler(ISalonContextService salonContext, IEmployeeRepository employeeRepository, IEmployeeServiceRepository employeeServiceRepository, ISalonWorkingPeriodRepository salonWorkingPeriodRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
        _employeeServiceRepository = employeeServiceRepository;
        _salonWorkingPeriodRepository = salonWorkingPeriodRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateEmployeeCommandResponse> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = new Employee(salonId.Value, request.FirstName);

        employee.UpdateInformation(request.LastName, request.PhoneNumber, request.Email, request.PhotoUrl, request.Description);

        if (request.WorkingScheduleMode == EmployeeWorkingScheduleMode.Custom)
            employee.UseCustomWorkingSchedule();

        await _employeeRepository.AddAsync(employee, cancellationToken);

        var salonWorkingPeriods = await _salonWorkingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);

        foreach (var salonPeriod in salonWorkingPeriods)
        {
            var employeePeriod = new EmployeeWorkingPeriod(
                salonId.Value,
                employee.Id,
                salonPeriod.DayOfWeek,
                salonPeriod.StartTime,
                salonPeriod.EndTime);

            await _employeeWorkingPeriodRepository.AddAsync(employeePeriod, cancellationToken);
        }

        await _employeeServiceRepository.AssignAllActiveServicesToEmployeeAsync(salonId.Value, employee.Id, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateEmployeeCommandResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.PhoneNumber,
            employee.Email,
            employee.PhotoUrl,
            employee.Description,
            employee.IsActive,
            employee.WorkingScheduleMode,
            employee.CreatedAt);
    }
}