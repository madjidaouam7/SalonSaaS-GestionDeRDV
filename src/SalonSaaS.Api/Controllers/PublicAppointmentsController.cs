using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Features.Appointments.Commands.Create;
using SalonSaaS.Application.Features.Appointments.Queries.GetAvailableSlots;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/appointments")]
[AllowAnonymous]
public sealed class PublicAppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicAppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    [ProducesResponseType(typeof(CreateAppointmentCommandResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentCommand command, [FromHeader(Name = "X-Salon-Slug")] string salonSlug, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(salonSlug))
            return BadRequest("Le header X-Salon-Slug est obligatoire.");

        var request = command with { IsPublic = true };

        var response = await _mediator.Send(request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }



    [HttpGet("available-slots")]
    [ProducesResponseType(typeof(IReadOnlyCollection<AvailableAppointmentSlotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetAvailableSlots([FromQuery] GetAvailableAppointmentSlotsQuery query, [FromHeader(Name = "X-Salon-Slug")] string salonSlug, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(salonSlug))
            return BadRequest("Le header X-Salon-Slug est obligatoire.");

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

}
