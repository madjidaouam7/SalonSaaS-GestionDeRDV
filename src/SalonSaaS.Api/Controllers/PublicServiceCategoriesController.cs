using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Features.ServiceCategories.Queries.GetAll;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/servicecategories")]
[AllowAnonymous]
public sealed class PublicServiceCategoriesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ISalonContextService _salonContext;

    public PublicServiceCategoriesController(ISender sender, ISalonContextService salonContext)
    {
        _sender = sender;
        _salonContext = salonContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<PublicServiceCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        [FromHeader(Name = "X-Salon-Slug")] string? salonSlug,
        CancellationToken cancellationToken)
    {
        var contextError = await ValidatePublicContextAsync(salonSlug, cancellationToken);
        if (contextError is not null)
            return contextError;

        var categories = await _sender.Send(new GetAllServiceCategoriesQuery(), cancellationToken);

        var response = categories
            .Where(category => category.IsActive)
            .Select(category => new PublicServiceCategoryResponse(
                category.Id,
                category.Name,
                category.DisplayOrder))
            .ToList();

        return Ok(response);
    }

    private async Task<IActionResult?> ValidatePublicContextAsync(
        string? salonSlug,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(salonSlug))
            return BadRequest("Le header X-Salon-Slug est obligatoire.");

        if (User.Identity?.IsAuthenticated == true)
            return Unauthorized();

        var salon = await _salonContext.GetCurrentSalonAsync(cancellationToken);
        return salon?.CanAcceptOnlineBookings == true ? null : NotFound();
    }
}

public sealed record PublicServiceCategoryResponse(Guid Id, string Name, int DisplayOrder);
