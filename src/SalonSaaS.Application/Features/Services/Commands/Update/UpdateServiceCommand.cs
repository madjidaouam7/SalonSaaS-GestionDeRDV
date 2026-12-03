using MediatR;

namespace SalonSaaS.Application.Features.Services.Commands.Update;

public sealed record UpdateServiceCommand(
    Guid Id,
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes
) : IRequest;