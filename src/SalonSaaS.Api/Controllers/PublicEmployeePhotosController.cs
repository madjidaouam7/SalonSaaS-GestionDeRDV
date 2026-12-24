using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Features.Employees.Queries.GetPhotoStorageKey;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/salons/{salonId:guid}/employees")]
[AllowAnonymous]
public sealed class PublicEmployeePhotosController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IEmployeePhotoStorage _photoStorage;

    public PublicEmployeePhotosController(
        ISender sender,
        IEmployeePhotoStorage photoStorage)
    {
        _sender = sender;
        _photoStorage = photoStorage;
    }

    [HttpGet("{employeeId:guid}/photo")]
    [Produces("image/jpeg", "image/png", "image/webp")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(
        Guid salonId,
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var storageKey = await _sender.Send(
            new GetEmployeePhotoStorageKeyQuery(employeeId, salonId),
            cancellationToken);

        if (string.IsNullOrWhiteSpace(storageKey))
            return NotFound();

        var photo = await _photoStorage.OpenReadAsync(storageKey, cancellationToken);
        if (photo is null)
            return NotFound();

        return File(photo.Content, photo.ContentType);
    }
}
