using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Api.DTOs.Services;
using SalonSaaS.Application.Features.Services.Commands.ChangeStatus;
using SalonSaaS.Application.Features.Services.Commands.Create;
using SalonSaaS.Application.Features.Services.Commands.Delete;
using SalonSaaS.Application.Features.Services.Commands.Update;
using SalonSaaS.Application.Features.Services.Queries.GetAll;
using SalonSaaS.Application.Features.Services.Queries.GetById;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ISender _sender;

    public ServicesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(CreateServiceCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateServiceRequestDto request, CancellationToken cancellationToken)
    {
        var command = new CreateServiceCommand(
            request.ServiceCategoryId,
            request.Name,
            request.Description,
            request.Price,
            request.DurationMinutes);

        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }



    [HttpGet]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllServicesQuery(), cancellationToken);

        return Ok(result);
    }



    [HttpGet("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(GetServiceByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetServiceByIdQuery(id), cancellationToken);

        return Ok(result);
    }



    [HttpPut("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, UpdateServiceRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateServiceCommand(
            id,
            request.ServiceCategoryId,
            request.Name,
            request.Description,
            request.Price,
            request.DurationMinutes);

        await _sender.Send(command, cancellationToken);

        return NoContent();
    }



    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteServiceCommand(id), cancellationToken);

        return NoContent();
    }



    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] bool isActive, CancellationToken cancellationToken)
    {
        await _sender.Send(new ChangeServiceStatusCommand(id, isActive), cancellationToken);

        return NoContent();
    }
}