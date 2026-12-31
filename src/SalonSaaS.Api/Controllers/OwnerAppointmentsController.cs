using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Features.Appointments.Commands.Create;
using SalonSaaS.Application.Features.Appointments.Commands.ChangeStatus;
using SalonSaaS.Application.Features.Appointments.Queries.GetAll;
using SalonSaaS.Application.Features.Appointments.Queries.GetById;
using SalonSaaS.Application.Features.Statistics.Queries.GetSalonStatistics;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/owner/appointments")]
[Authorize(Policy = "OwnerOnly")]
public sealed class OwnerAppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OwnerAppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateAppointmentCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        var request = command with { IsPublic = false };

        var response = await _mediator.Send(request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }




    [HttpPatch("{appointmentId:guid}/status")]
    [ProducesResponseType(typeof(ChangeAppointmentStatusCommandResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(Guid appointmentId, [FromBody] ChangeAppointmentStatusCommand command, CancellationToken cancellationToken)
    {
        var request = command with { AppointmentId = appointmentId };

        var response = await _mediator.Send(request, cancellationToken);

        return Ok(response);
    }



    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<GetAllAppointmentsQueryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllAppointmentsQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }



    [HttpGet("{appointmentId:guid}")]
    [ProducesResponseType(typeof(GetAllAppointmentsQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid appointmentId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetAppointmentByIdQuery(appointmentId), cancellationToken);

        return Ok(response);
    }




    [HttpGet("statistics")]
    [ProducesResponseType(typeof(GetSalonStatisticsQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatistics([FromQuery] GetSalonStatisticsQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

}
