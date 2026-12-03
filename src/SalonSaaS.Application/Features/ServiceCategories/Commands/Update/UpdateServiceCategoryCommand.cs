using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Update;

public sealed record UpdateServiceCategoryCommand(
    Guid Id,
    string Name,
    int DisplayOrder) : IRequest<UpdateServiceCategoryResponse>;

public sealed record UpdateServiceCategoryResponse(
    Guid Id,
    string Name,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt);