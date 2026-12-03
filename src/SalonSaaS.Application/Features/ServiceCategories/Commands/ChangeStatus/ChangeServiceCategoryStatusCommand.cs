using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.ChangeStatus;

public sealed record ChangeServiceCategoryStatusCommand(
    Guid Id,
    bool IsActive) : IRequest<ChangeServiceCategoryStatusResponse>;

public sealed record ChangeServiceCategoryStatusResponse(
    Guid Id,
    string Name,
    bool IsActive);