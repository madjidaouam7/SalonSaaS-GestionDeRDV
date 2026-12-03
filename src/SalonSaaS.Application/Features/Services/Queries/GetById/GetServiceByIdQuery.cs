using MediatR;

namespace SalonSaaS.Application.Features.Services.Queries.GetById;

public sealed record GetServiceByIdQuery(Guid Id) : IRequest<GetServiceByIdResponse>;

public sealed record GetServiceByIdResponse(
    Guid Id,
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    DateTime CreatedAt
);