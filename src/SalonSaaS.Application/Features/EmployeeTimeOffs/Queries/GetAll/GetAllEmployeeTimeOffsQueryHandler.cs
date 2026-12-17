using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Queries.GetEmployeeTimeOffs;

public class GetEmployeeTimeOffsQueryHandler : IRequestHandler<GetEmployeeTimeOffsQuery, IReadOnlyCollection<EmployeeTimeOffResponse>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeTimeOffRepository _timeOffRepository;
    private readonly ISalonContextService _salonContext;

    public GetEmployeeTimeOffsQueryHandler(IEmployeeRepository employeeRepository, IEmployeeTimeOffRepository timeOffRepository, ISalonContextService salonContext)
    {
        _employeeRepository = employeeRepository;
        _timeOffRepository = timeOffRepository;
        _salonContext = salonContext;
    }

    public async Task<IReadOnlyCollection<EmployeeTimeOffResponse>> Handle(GetEmployeeTimeOffsQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        var timeOffs = await _timeOffRepository.GetAllAsync(salonId.Value, employee.Id, cancellationToken);

        return timeOffs.Select(x => new EmployeeTimeOffResponse(
            x.Id,
            x.EmployeeId,
            x.StartDateTime,
            x.EndDateTime,
            x.Reason,
            SalonTimeZone.AsUtc(x.CreatedAt)
        )).ToList();
    }
}
