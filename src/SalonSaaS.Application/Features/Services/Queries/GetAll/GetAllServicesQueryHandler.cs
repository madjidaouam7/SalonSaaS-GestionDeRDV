using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Services.Queries.GetAll;

public sealed class GetAllServicesQueryHandler : IRequestHandler<GetAllServicesQuery, IReadOnlyCollection<GetAllServicesResponse>>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly ISalonContextService _salonContextService;

    public GetAllServicesQueryHandler(IServiceRepository serviceRepository, ISalonContextService salonContextService)
    {
        _serviceRepository = serviceRepository;
        _salonContextService = salonContextService;
    }

    public async Task<IReadOnlyCollection<GetAllServicesResponse>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Salon introuvable.");

        var services = await _serviceRepository.GetAllAsync(salonId.Value, cancellationToken);

        return services.Select(service => new GetAllServicesResponse(
            service.Id,
            service.ServiceCategoryId,
            service.Name,
            service.Description,
            service.Price,
            service.DurationMinutes,
            service.IsActive,
            service.CreatedAt
        )).ToList();
    }
}