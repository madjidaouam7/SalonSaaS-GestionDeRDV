
using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
namespace SalonSaaS.Application.Features.Employees.Commands.ResetWorkingSchedule;

public class ResetEmployeeWorkingScheduleCommandHandler : IRequestHandler<ResetEmployeeWorkingScheduleCommand>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public ResetEmployeeWorkingScheduleCommandHandler(IEmployeeRepository employeeRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ResetEmployeeWorkingScheduleCommand request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("L'identifiant de l'employé est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        var employeeWorkingPeriods = await _employeeWorkingPeriodRepository.GetAllAsync(salonId.Value, employee.Id, cancellationToken);

        foreach (var period in employeeWorkingPeriods)
            _employeeWorkingPeriodRepository.Delete(period);

        employee.UseSalonWorkingSchedule();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
