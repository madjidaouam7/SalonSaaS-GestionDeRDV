using MediatR;

namespace SalonSaaS.Application.Features.Services.Commands.Create;

public sealed record CreateServiceCommand(
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes
) : IRequest<CreateServiceCommandResponse>;

public sealed record CreateServiceCommandResponse(
    Guid Id,
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes,
    bool IsActive,
    DateTime CreatedAt
);