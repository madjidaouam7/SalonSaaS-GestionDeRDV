using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Queries.GetAll;

public sealed record GetAllServiceCategoriesQuery
    : IRequest<IReadOnlyCollection<ServiceCategoryResponse>>;

public sealed record ServiceCategoryResponse(
    Guid Id,
    string Name,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt
);
