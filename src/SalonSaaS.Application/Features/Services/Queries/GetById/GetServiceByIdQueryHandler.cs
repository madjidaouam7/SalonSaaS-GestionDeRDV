using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Services.Queries.GetById;

public sealed class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, GetServiceByIdResponse>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly ISalonContextService _salonContextService;

    public GetServiceByIdQueryHandler(IServiceRepository serviceRepository, ISalonContextService salonContextService)
    {
        _serviceRepository = serviceRepository;
        _salonContextService = salonContextService;
    }

    public async Task<GetServiceByIdResponse> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant du service est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Salon introuvable.");

        var service = await _serviceRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        return new GetServiceByIdResponse(
            service.Id,
            service.ServiceCategoryId,
            service.Name,
            service.Description,
            service.Price,
            service.DurationMinutes,
            service.IsActive,
            service.CreatedAt
        );
    }
}