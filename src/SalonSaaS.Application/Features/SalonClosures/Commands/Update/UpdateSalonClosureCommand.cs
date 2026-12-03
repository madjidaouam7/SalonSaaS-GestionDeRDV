using MediatR;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Update;

public record UpdateSalonClosureCommand(
    Guid Id,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason) : IRequest<UpdateSalonClosureResponse>;

public record UpdateSalonClosureResponse(
    Guid Id,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt);