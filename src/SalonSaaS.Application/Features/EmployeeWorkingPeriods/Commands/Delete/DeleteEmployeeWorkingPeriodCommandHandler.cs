
using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Delete;

public class DeleteEmployeeWorkingPeriodCommandHandler : IRequestHandler<DeleteEmployeeWorkingPeriodCommand>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEmployeeWorkingPeriodCommandHandler(IEmployeeRepository employeeRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteEmployeeWorkingPeriodCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de la période de travail est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var workingPeriod = await _employeeWorkingPeriodRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (workingPeriod is null)
            throw new NotFoundException("La période de travail demandée est introuvable.");

        var employee = await _employeeRepository.GetByIdAsync(workingPeriod.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        _employeeWorkingPeriodRepository.Delete(workingPeriod);

        if (employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Default)
            employee.UseCustomWorkingSchedule();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
