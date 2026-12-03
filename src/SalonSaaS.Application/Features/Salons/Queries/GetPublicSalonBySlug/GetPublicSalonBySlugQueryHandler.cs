using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Salons.Queries.GetPublicSalonBySlug;

public sealed class GetPublicSalonBySlugQueryHandler
    : IRequestHandler<GetPublicSalonBySlugQuery, GetPublicSalonBySlugResponse>
{
    private readonly ISalonRepository _salonRepository;

    public GetPublicSalonBySlugQueryHandler(ISalonRepository salonRepository)
    {
        _salonRepository = salonRepository;
    }

    public async Task<GetPublicSalonBySlugResponse> Handle(
        GetPublicSalonBySlugQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Slug))
            throw new NotFoundException("Le salon demandé est introuvable ou non publié.");

        var slug = request.Slug.Trim().ToLowerInvariant();
        var salon = await _salonRepository.GetBySlugAsync(slug, cancellationToken);

        if (salon is null || !salon.IsPublished)
            throw new NotFoundException("Le salon demandé est introuvable ou non publié.");

        return new GetPublicSalonBySlugResponse(
            salon.Id,
            salon.Name,
            salon.Slug,
            salon.PhoneNumber,
            salon.Email,
            salon.Address,
            salon.Description);
    }
}
