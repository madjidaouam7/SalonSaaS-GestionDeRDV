using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Features.ServiceCategories.Queries.GetAll;
using SalonSaaS.Application.Features.Services.Queries.GetAll;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/services")]
[AllowAnonymous]
public sealed class PublicServicesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ISalonContextService _salonContext;

    public PublicServicesController(ISender sender, ISalonContextService salonContext)
    {
        _sender = sender;
        _salonContext = salonContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<PublicServiceResponse>), StatusCodes.Status200OK)]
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
        var activeCategoryIds = categories
            .Where(category => category.IsActive)
            .Select(category => category.Id)
            .ToHashSet();

        var services = await _sender.Send(new GetAllServicesQuery(), cancellationToken);

        var response = services
            .Where(service => service.IsActive && activeCategoryIds.Contains(service.ServiceCategoryId))
            .Select(service => new PublicServiceResponse(
                service.Id,
                service.ServiceCategoryId,
                service.Name,
                service.Description,
                service.Price,
                service.DurationMinutes))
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

public sealed record PublicServiceResponse(
    Guid Id,
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes);
