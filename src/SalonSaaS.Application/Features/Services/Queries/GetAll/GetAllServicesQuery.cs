using MediatR;

namespace SalonSaaS.Application.Features.Services.Queries.GetAll;

public sealed record GetAllServicesQuery
    : IRequest<IReadOnlyCollection<GetAllServicesResponse>>;

public sealed record GetAllServicesResponse(
    Guid Id,
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    DateTime CreatedAt
);