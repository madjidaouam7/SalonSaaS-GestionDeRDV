using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.ServiceCategories.Queries.GetById;

public sealed class GetServiceCategoryByIdQueryHandler : IRequestHandler<GetServiceCategoryByIdQuery, ServiceCategoryDetailsResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;

    public GetServiceCategoryByIdQueryHandler(ISalonContextService salonContext, IServiceCategoryRepository repository)
    {
        _salonContext = salonContext;
        _repository = repository;
    }

    public async Task<ServiceCategoryDetailsResponse> Handle(GetServiceCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");
        }

        var category = await _repository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("La catégorie demandée est introuvable.");
        }

        return new ServiceCategoryDetailsResponse(
            category.Id,
            category.Name,
            category.DisplayOrder,
            category.IsActive,
            category.CreatedAt);
    }
}

public sealed record ServiceCategoryDetailsResponse(
    Guid Id,
    string Name,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt
);
