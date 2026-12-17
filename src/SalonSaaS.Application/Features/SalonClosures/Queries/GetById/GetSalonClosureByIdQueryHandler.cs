using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.SalonClosures.Queries.GetById;

public class GetSalonClosureByIdQueryHandler : IRequestHandler<GetSalonClosureByIdQuery, GetSalonClosureByIdResponse>
{
    private readonly ISalonClosureRepository _salonClosureRepository;
    private readonly ISalonContextService _salonContextService;

    public GetSalonClosureByIdQueryHandler(ISalonClosureRepository salonClosureRepository, ISalonContextService salonContextService)
    {
        _salonClosureRepository = salonClosureRepository;
        _salonContextService = salonContextService;
    }

    public async Task<GetSalonClosureByIdResponse> Handle(GetSalonClosureByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de la fermeture est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var closure = await _salonClosureRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (closure is null)
            throw new NotFoundException("La fermeture demandée est introuvable.");

        return new GetSalonClosureByIdResponse(
            closure.Id,
            closure.StartDateTime,
            closure.EndDateTime,
            closure.Reason,
            SalonTimeZone.AsUtc(closure.CreatedAt));
    }
}