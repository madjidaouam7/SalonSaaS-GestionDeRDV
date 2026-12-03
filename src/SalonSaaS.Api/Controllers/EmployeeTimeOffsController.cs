using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Api.DTOs.EmployeeTimeOffs;
using SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Create;
using SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Update;
using SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Delete;
using SalonSaaS.Application.Features.EmployeeTimeOffs.Queries.GetEmployeeTimeOffs;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Authorize(Policy = "OwnerOnly")]
[Route("api/employees/{employeeId:guid}/time-offs")]
public class EmployeeTimeOffsController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeeTimeOffsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateEmployeeTimeOffResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(Guid employeeId, [FromBody] CreateEmployeeTimeOffRequestDto request, CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeTimeOffCommand(employeeId, request.StartDateTime, request.EndDateTime, request.Reason);

        var response = await _sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }





    [HttpPut("{timeOffId:guid}")]
    [ProducesResponseType(typeof(UpdateEmployeeTimeOffResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid employeeId, Guid timeOffId, [FromBody] UpdateEmployeeTimeOffRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeTimeOffCommand(timeOffId, employeeId, request.StartDateTime, request.EndDateTime, request.Reason);

        var response = await _sender.Send(command, cancellationToken);

        return Ok(response);
    }




    [HttpDelete("{timeOffId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid employeeId, Guid timeOffId, CancellationToken cancellationToken)
    {
        var command = new DeleteEmployeeTimeOffCommand(timeOffId, employeeId);

        await _sender.Send(command, cancellationToken);

        return NoContent();
    }




    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<EmployeeTimeOffResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid employeeId, CancellationToken cancellationToken)
    {
        var query = new GetEmployeeTimeOffsQuery(employeeId);

        var response = await _sender.Send(query, cancellationToken);

        return Ok(response);
    }

}
