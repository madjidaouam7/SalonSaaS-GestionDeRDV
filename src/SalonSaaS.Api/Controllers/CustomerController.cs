using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Api.DTOs.Customers;
using SalonSaaS.Application.Features.Customers.Queries.GetAll;
using SalonSaaS.Application.Features.Customers.Queries.GetById;
using SalonSaaS.Application.Features.Customers.Commands.Update;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Authorize(Policy = "OwnerOnly")]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<GetAllCustomersResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllCustomersQuery();

        var response = await _sender.Send(query, cancellationToken);

        return Ok(response);
    }




    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetCustomerByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCustomerByIdQuery(id);

        var response = await _sender.Send(query, cancellationToken);

        return Ok(response);
    }




    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateCustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateCustomerCommand(id, request.FirstName, request.LastName, request.PhoneNumber, request.Email, request.Note);

        var response = await _sender.Send(command, cancellationToken);

        return Ok(response);
    }

}
