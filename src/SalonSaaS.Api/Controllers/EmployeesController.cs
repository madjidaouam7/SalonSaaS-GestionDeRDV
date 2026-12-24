using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Api.DTOs.Employees;
using SalonSaaS.Application.Features.Employees.Commands.Create;
using SalonSaaS.Application.Features.Employees.Commands.DeletePhoto;
using SalonSaaS.Application.Features.Employees.Commands.UploadPhoto;
using SalonSaaS.Application.Features.Employees.Queries.GetAll;
using SalonSaaS.Application.Features.Employees.Queries.GetById;
using SalonSaaS.Application.Features.Employees.Commands.Update;
using SalonSaaS.Application.Features.Employees.Commands.Delete;
using SalonSaaS.Application.Features.Employees.Commands.ChangeStatus;
using SalonSaaS.Application.Features.Employees.Queries.GetByService;
using SalonSaaS.Application.Features.Employees.Commands.AssignService;
using SalonSaaS.Application.Features.Employees.Commands.RemoveService;
using SalonSaaS.Application.Features.Employees.Commands.ResetWorkingSchedule;
using SalonSaaS.Application.Features.Employees.Commands.SetDayOff;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class EmployeesController : ControllerBase
{
    private const long MaximumPhotoSizeBytes = 5 * 1024 * 1024;
    private const long MaximumPhotoRequestSizeBytes = MaximumPhotoSizeBytes + 64 * 1024;
    private static readonly HashSet<string> AllowedPhotoExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly ISender _sender;
    private readonly ISalonContextService _salonContext;
    private readonly Uri _publicApiBaseUri;

    public EmployeesController(
        ISender sender,
        ISalonContextService salonContext,
        IConfiguration configuration)
    {
        _sender = sender;
        _salonContext = salonContext;
        _publicApiBaseUri = GetPublicApiBaseUri(configuration);
    }

    [HttpPost("{employeeId:guid}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaximumPhotoRequestSizeBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaximumPhotoRequestSizeBytes)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadPhoto(
        Guid employeeId,
        [FromForm(Name = "file")] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new ProblemDetails
            {
                Title = "Fichier photo manquant",
                Detail = "Sélectionnez une image JPG, PNG ou WebP."
            });

        if (file.Length > MaximumPhotoSizeBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new ProblemDetails
            {
                Title = "Fichier trop volumineux",
                Detail = "La taille maximale d'une photo est de 5 Mio."
            });

        var fileExtension = Path.GetExtension(file.FileName);
        if (!AllowedPhotoExtensions.Contains(fileExtension))
            return BadRequest(new ProblemDetails
            {
                Title = "Format non pris en charge",
                Detail = "Les formats autorisés sont JPG, JPEG, PNG et WebP."
            });

        var salon = await _salonContext.GetCurrentSalonAsync(cancellationToken);
        if (salon is null)
            return Forbid();

        var photoUrl = new Uri(
            _publicApiBaseUri,
            $"/api/public/salons/{salon.Id:D}/employees/{employeeId:D}/photo")
            .AbsoluteUri;

        await using var content = file.OpenReadStream();
        await _sender.Send(
            new UploadEmployeePhotoCommand(employeeId, content, fileExtension, photoUrl),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{employeeId:guid}/photo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePhoto(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteEmployeePhotoCommand(employeeId), cancellationToken);

        return NoContent();
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateEmployeeCommandResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequestDto request, CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeCommand(
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.Email,
            request.PhotoUrl,
            request.Description);

        var response = await _sender.Send(command, cancellationToken);

        return Created($"/api/employees/{response.Id}", response);
    }



    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<GetAllEmployeesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetAllEmployeesQuery(), cancellationToken);

        return Ok(response);
    }



    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetEmployeeByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);

        return Ok(response);
    }



    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateEmployeeCommandResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeCommand(
            id,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.Email,
            request.Description);

        var response = await _sender.Send(command, cancellationToken);

        return Ok(response);
    }



    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteEmployeeCommand(id), cancellationToken);

        return NoContent();
    }



    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] bool isActive, CancellationToken cancellationToken)
    {
        await _sender.Send(new ChangeEmployeeStatusCommand(id, isActive), cancellationToken);

        return NoContent();
    }



    [HttpGet("by-service/{serviceId:guid}")]
    public async Task<ActionResult<GetEmployeesByServiceResponse>> GetByService(Guid serviceId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmployeesByServiceQuery(serviceId), cancellationToken);

        return Ok(result);
    }



    [HttpPost("{employeeId:guid}/services/{serviceId:guid}")]
    public async Task<IActionResult> AssignService(Guid employeeId, Guid serviceId, CancellationToken cancellationToken)
    {
        await _sender.Send(new AssignServiceToEmployeeCommand(employeeId, serviceId), cancellationToken);

        return NoContent();
    }



    [HttpDelete("{employeeId:guid}/services/{serviceId:guid}")]
    public async Task<IActionResult> RemoveService(Guid employeeId, Guid serviceId, CancellationToken cancellationToken)
    {
        await _sender.Send(new RemoveServiceFromEmployeeCommand(employeeId, serviceId), cancellationToken);

        return NoContent();
    }



    [HttpPut("{employeeId:guid}/working-schedule/reset")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ResetWorkingSchedule(Guid employeeId, CancellationToken cancellationToken)
    {
        await _sender.Send(new ResetEmployeeWorkingScheduleCommand(employeeId), cancellationToken);

        return NoContent();
    }

    [HttpPut("{employeeId:guid}/days-off")]
    [ProducesResponseType(typeof(SetEmployeeDayOffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetDayOff(Guid employeeId, [FromBody] SetEmployeeDayOffRequestDto request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            new SetEmployeeDayOffCommand(employeeId, request.DayOfWeek, request.IsDayOff),
            cancellationToken);

        return Ok(response);
    }

    private static Uri GetPublicApiBaseUri(IConfiguration configuration)
    {
        var value = configuration["EmployeePhotos:PublicBaseUrl"];
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "EmployeePhotos:PublicBaseUrl doit être une URL HTTP(S) absolue.");
        }

        return new Uri(uri.AbsoluteUri.TrimEnd('/') + "/", UriKind.Absolute);
    }
}
