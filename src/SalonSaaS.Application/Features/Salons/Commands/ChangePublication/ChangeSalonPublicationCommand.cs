using MediatR;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangePublication;

public sealed record ChangeSalonPublicationCommand(bool IsPublished) : IRequest;