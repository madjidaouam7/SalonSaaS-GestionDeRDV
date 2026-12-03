using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetById;

public class GetEmployeeWorkingPeriodByIdQueryHandler : IRequestHandler<GetEmployeeWorkingPeriodByIdQuery, GetEmployeeWorkingPeriodByIdResponse>
{
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;
    private readonly ISalonContextService _salonContextService;

    public GetEmployeeWorkingPeriodByIdQueryHandler(IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository, ISalonContextService salonContextService)
    {
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
        _salonContextService = salonContextService;
    }

    public async Task<GetEmployeeWorkingPeriodByIdResponse> Handle(GetEmployeeWorkingPeriodByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de la période de travail est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var workingPeriod = await _employeeWorkingPeriodRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (workingPeriod is null)
            throw new NotFoundException("La période de travail demandée est introuvable.");

        return new GetEmployeeWorkingPeriodByIdResponse(
            workingPeriod.Id,
            workingPeriod.EmployeeId,
            workingPeriod.DayOfWeek,
            workingPeriod.StartTime,
            workingPeriod.EndTime);
    }
}