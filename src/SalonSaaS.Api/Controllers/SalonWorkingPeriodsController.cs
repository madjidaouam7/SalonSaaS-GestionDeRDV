using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Api.DTOs.SalonWorkingPeriods;
using SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Create;
using SalonSaaS.Application.Features.SalonWorkingPeriods.Queries.GetAll;
using SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Update;
using SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Delete;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class SalonWorkingPeriodsController : ControllerBase
{
    private readonly ISender _sender;

    public SalonWorkingPeriodsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(IReadOnlyCollection<CreateSalonWorkingPeriodResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateSalonWorkingPeriodCommand command, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }



    [HttpGet]
    [ProducesResponseType(typeof(GetAllSalonWorkingPeriodsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<GetAllSalonWorkingPeriodsResponse>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllSalonWorkingPeriodsQuery(), cancellationToken);

        return Ok(result);
    }



    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, UpdateSalonWorkingPeriodRequestDto request, CancellationToken cancellationToken)
    {
        await _sender.Send(
            new UpdateSalonWorkingPeriodCommand(id, request.DayOfWeek, request.StartTime, request.EndTime),
            cancellationToken);

        return NoContent();
    }



    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteSalonWorkingPeriodCommand(id), cancellationToken);

        return NoContent();
    }
}