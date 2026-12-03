using MediatR;

namespace SalonSaaS.Application.Features.SalonClosures.Queries.GetById;

public record GetSalonClosureByIdQuery(Guid Id) : IRequest<GetSalonClosureByIdResponse>;

public record GetSalonClosureByIdResponse(
    Guid Id,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt);