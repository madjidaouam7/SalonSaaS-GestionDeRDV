using MediatR;

namespace SalonSaaS.Application.Features.Services.Commands.Delete;

public sealed record DeleteServiceCommand(Guid Id) : IRequest;