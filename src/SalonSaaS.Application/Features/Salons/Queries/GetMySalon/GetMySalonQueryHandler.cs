using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Salons.Queries.GetMySalon;

public sealed class GetMySalonQueryHandler : IRequestHandler<GetMySalonQuery, GetMySalonQueryResponse>
{
    private readonly ISalonContextService _salonContextService;

    public GetMySalonQueryHandler(ISalonContextService salonContextService)
    {
        _salonContextService = salonContextService;
    }

    public async Task<GetMySalonQueryResponse> Handle(GetMySalonQuery request, CancellationToken cancellationToken)
    {
        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon n'est associé à cet utilisateur.");

        return new GetMySalonQueryResponse(
            salon.Id,
            salon.Name,
            salon.Slug,
            salon.PhoneNumber,
            salon.Email,
            salon.Address,
            salon.Description,
            salon.IsPublished,
            salon.CreatedAt,
            salon.SetupAssistantStatus,
            salon.CurrentSetupStep,
            salon.SetupCompletedAt,
            salon.IsSetupDeferred
        );
    }
}