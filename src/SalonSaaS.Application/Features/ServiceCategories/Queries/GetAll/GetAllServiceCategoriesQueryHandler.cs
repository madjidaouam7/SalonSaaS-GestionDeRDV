using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.ServiceCategories.Queries.GetAll;

public sealed class GetAllServiceCategoriesQueryHandler
    : IRequestHandler<GetAllServiceCategoriesQuery,
        IReadOnlyCollection<ServiceCategoryResponse>>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;

    public GetAllServiceCategoriesQueryHandler(
        ISalonContextService salonContext,
        IServiceCategoryRepository repository)
    {
        _salonContext = salonContext;
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<ServiceCategoryResponse>> Handle(
        GetAllServiceCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(
            cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Aucun salon n'est associé à cet utilisateur.");
        }

        var categories = await _repository.GetAllAsync(
            salonId.Value,
            cancellationToken);

        return categories
            .Select(category => new ServiceCategoryResponse(
                category.Id,
                category.Name,
                category.DisplayOrder,
                category.IsActive,
                category.CreatedAt))
            .ToList();
    }
}
