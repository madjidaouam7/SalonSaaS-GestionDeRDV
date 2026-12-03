using MediatR;

namespace SalonSaaS.Application.Features.SalonClosures.Queries.GetAll;

public record GetAllSalonClosuresQuery : IRequest<GetAllSalonClosuresResponse>;

public record GetAllSalonClosuresResponse(
    IReadOnlyCollection<SalonClosureDto> Closures);

public record SalonClosureDto(
    Guid Id,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt);