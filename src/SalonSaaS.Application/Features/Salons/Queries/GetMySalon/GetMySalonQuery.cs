using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Salons.Queries.GetMySalon;

public sealed record GetMySalonQuery : IRequest<GetMySalonQueryResponse>;

public sealed record GetMySalonQueryResponse(
    Guid Id,
    string Name,
    string Slug,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Description,
    bool IsPublished,
    DateTime CreatedAt,
    SetupAssistantStatus SetupAssistantStatus,
    SetupAssistantStep? CurrentSetupStep,
    DateTime? SetupCompletedAt,
    bool IsSetupDeferred
);