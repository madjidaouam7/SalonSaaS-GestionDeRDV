using MediatR;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Create;

public record CreateSalonClosureCommand(
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason) : IRequest<CreateSalonClosureResponse>;

public record CreateSalonClosureResponse(
    Guid Id,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt);