using MediatR;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Delete;

public record DeleteSalonClosureCommand(Guid Id) : IRequest;