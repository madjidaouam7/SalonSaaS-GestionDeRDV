using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Create;

public sealed record CreateServiceCategoryCommand(
    string Name,
    int DisplayOrder
) : IRequest<CreateServiceCategoryResponse>;

public sealed record CreateServiceCategoryResponse(
    Guid Id,
    string Name,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt
);
