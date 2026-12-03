using MediatR;

namespace SalonSaaS.Application.Features.Services.Commands.ChangeStatus;

public sealed record ChangeServiceStatusCommand(
    Guid Id,
    bool IsActive
) : IRequest;