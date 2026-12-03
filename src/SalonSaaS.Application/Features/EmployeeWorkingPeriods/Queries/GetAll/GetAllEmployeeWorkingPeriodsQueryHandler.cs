using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetAll;

public class GetAllEmployeeWorkingPeriodsQueryHandler : IRequestHandler<GetAllEmployeeWorkingPeriodsQuery, GetAllEmployeeWorkingPeriodsResponse>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonContextService _salonContextService;

    public GetAllEmployeeWorkingPeriodsQueryHandler(IEmployeeRepository employeeRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonContextService salonContextService)
    {
        _employeeRepository = employeeRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonContextService = salonContextService;
    }

    public async Task<GetAllEmployeeWorkingPeriodsResponse> Handle(GetAllEmployeeWorkingPeriodsQuery request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId == Guid.Empty)
            throw new ArgumentException("L'identifiant de l'employé est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        var workingPeriods = await _employeeWorkingPeriodRepository.GetAllAsync(salonId.Value, employee.Id, cancellationToken);

        var result = workingPeriods.Select(x => new EmployeeWorkingPeriodDto(
            x.Id,
            x.EmployeeId,
            x.DayOfWeek,
            x.StartTime,
            x.EndTime)).ToList();

        return new GetAllEmployeeWorkingPeriodsResponse(result);
    }
}