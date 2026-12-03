using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Api.DTOs.SalonClosures;
using SalonSaaS.Application.Features.SalonClosures.Commands.Create;
using SalonSaaS.Application.Features.SalonClosures.Queries.GetAll;
using SalonSaaS.Application.Features.SalonClosures.Queries.GetById;
using SalonSaaS.Application.Features.SalonClosures.Commands.Update;
using SalonSaaS.Application.Features.SalonClosures.Commands.Delete;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class SalonClosuresController : ControllerBase
{
    private readonly ISender _sender;

    public SalonClosuresController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateSalonClosureResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreateSalonClosureResponse>> Create(CreateSalonClosureRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateSalonClosureCommand(request.StartDateTime, request.EndDateTime, request.Reason), cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }



    [HttpGet]
    [ProducesResponseType(typeof(GetAllSalonClosuresResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<GetAllSalonClosuresResponse>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllSalonClosuresQuery(), cancellationToken);

        return Ok(result);
    }



    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetSalonClosureByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSalonClosureByIdQuery(id), cancellationToken);

        return Ok(result);
    }



    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateSalonClosureResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSalonClosureRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateSalonClosureCommand(id, request.StartDateTime, request.EndDateTime, request.Reason);

        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }



    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteSalonClosureCommand(id), cancellationToken);

        return NoContent();
    }
}