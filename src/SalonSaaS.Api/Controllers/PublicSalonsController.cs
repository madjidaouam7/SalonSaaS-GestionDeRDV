using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Features.Salons.Queries.GetPublicSalonBySlug;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/salons")]
[AllowAnonymous]
public sealed class PublicSalonsController : ControllerBase
{
    private readonly ISender _sender;

    public PublicSalonsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(GetPublicSalonBySlugResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetPublicSalonBySlugQuery(slug), cancellationToken);

        return Ok(result);
    }
}
