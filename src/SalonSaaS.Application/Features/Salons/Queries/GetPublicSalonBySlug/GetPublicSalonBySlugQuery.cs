using MediatR;

namespace SalonSaaS.Application.Features.Salons.Queries.GetPublicSalonBySlug;

public sealed record GetPublicSalonBySlugQuery(string Slug)
    : IRequest<GetPublicSalonBySlugResponse>;

public sealed record GetPublicSalonBySlugResponse(
    Guid Id,
    string Name,
    string Slug,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Description);
