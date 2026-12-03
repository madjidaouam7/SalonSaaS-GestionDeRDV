using MediatR;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangeSlug;

public sealed record ChangeSalonSlugCommand(string Slug) : IRequest;