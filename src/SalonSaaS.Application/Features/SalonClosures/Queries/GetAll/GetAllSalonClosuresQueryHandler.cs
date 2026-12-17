using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.SalonClosures.Queries.GetAll;

public class GetAllSalonClosuresQueryHandler : IRequestHandler<GetAllSalonClosuresQuery, GetAllSalonClosuresResponse>
{
    private readonly ISalonClosureRepository _closureRepository;
    private readonly ISalonContextService _salonContext;

    public GetAllSalonClosuresQueryHandler(ISalonClosureRepository closureRepository, ISalonContextService salonContext)
    {
        _closureRepository = closureRepository;
        _salonContext = salonContext;
    }

    public async Task<GetAllSalonClosuresResponse> Handle(GetAllSalonClosuresQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var closures = await _closureRepository.GetAllAsync(salonId.Value, cancellationToken);

        var result = closures.Select(x => new SalonClosureDto(
            x.Id,
            x.StartDateTime,
            x.EndDateTime,
            x.Reason,
            SalonTimeZone.AsUtc(x.CreatedAt)
        )).ToList();

        return new GetAllSalonClosuresResponse(result);
    }
}