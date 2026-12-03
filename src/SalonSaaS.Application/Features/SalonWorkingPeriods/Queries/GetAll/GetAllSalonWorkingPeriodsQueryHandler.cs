using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Queries.GetAll;

public class GetAllSalonWorkingPeriodsQueryHandler : IRequestHandler<GetAllSalonWorkingPeriodsQuery, GetAllSalonWorkingPeriodsResponse>
{
    private readonly ISalonWorkingPeriodRepository _workingPeriodRepository;
    private readonly ISalonContextService _salonContext;

    public GetAllSalonWorkingPeriodsQueryHandler(ISalonWorkingPeriodRepository workingPeriodRepository, ISalonContextService salonContext)
    {
        _workingPeriodRepository = workingPeriodRepository;
        _salonContext = salonContext;
    }

    public async Task<GetAllSalonWorkingPeriodsResponse> Handle(GetAllSalonWorkingPeriodsQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var workingPeriods = await _workingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);

        var result = workingPeriods.Select(x => new SalonWorkingPeriodDto(
            x.Id,
            x.DayOfWeek,
            x.StartTime,
            x.EndTime
        )).ToList();

        return new GetAllSalonWorkingPeriodsResponse(result);
    }
}