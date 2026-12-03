using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using SalonSaaS.Api.DTOs.EmployeeWorkingPeriods;
using SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Create;
using SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetAll;
using SalonSaaS.Application.Features.EmployeeWorkingPeriods.Queries.GetById;
using SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Update;
using SalonSaaS.Application.Features.EmployeeWorkingPeriods.Commands.Delete;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "OwnerOnly")]
public class EmployeeWorkingPeriodsController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeeWorkingPeriodsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("{employeeId:guid}")]
    [ProducesResponseType(typeof(CreateEmployeeWorkingPeriodResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(Guid employeeId, [FromBody] CreateEmployeeWorkingPeriodRequestDto request, CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeWorkingPeriodCommand(
            employeeId,
            request.DayOfWeek,
            request.StartTime,
            request.EndTime);

        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }



    [HttpGet("employee/{employeeId:guid}")]
    [ProducesResponseType(typeof(GetAllEmployeeWorkingPeriodsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid employeeId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllEmployeeWorkingPeriodsQuery(employeeId), cancellationToken);

        return Ok(result);
    }



    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetEmployeeWorkingPeriodByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEmployeeWorkingPeriodByIdQuery(id), cancellationToken);

        return Ok(result);
    }



    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateEmployeeWorkingPeriodResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeWorkingPeriodRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeWorkingPeriodCommand(id, request.DayOfWeek, request.StartTime, request.EndTime);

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
        await _sender.Send(new DeleteEmployeeWorkingPeriodCommand(id), cancellationToken);

        return NoContent();
    }
}