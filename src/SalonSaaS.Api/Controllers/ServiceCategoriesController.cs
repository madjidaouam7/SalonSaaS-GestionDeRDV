using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Features.ServiceCategories.Commands.Create;
using SalonSaaS.Application.Features.ServiceCategories.Queries.GetAll;
using SalonSaaS.Application.Features.ServiceCategories.Queries.GetById;
using SalonSaaS.Application.Features.ServiceCategories.Commands.Update;
using SalonSaaS.Application.Features.ServiceCategories.Commands.Delete;
using SalonSaaS.Application.Features.ServiceCategories.Commands.ChangeStatus;
using SalonSaaS.Api.DTOs.ServiceCategories;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceCategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public ServiceCategoriesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(CreateServiceCategoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateServiceCategoryCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }




    [HttpGet]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(IReadOnlyCollection<ServiceCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllServiceCategoriesQuery(), cancellationToken);

        return Ok(result);
    }




    [HttpGet("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(ServiceCategoryDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetServiceCategoryByIdQuery(id), cancellationToken);

        return Ok(result);
    }



    [HttpPut("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(UpdateServiceCategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, UpdateServiceCategoryRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateServiceCategoryCommand(id, request.Name, request.DisplayOrder);

        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }



    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteServiceCategoryCommand(id), cancellationToken);

        return NoContent();
    }



    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "OwnerOnly")]
    [ProducesResponseType(typeof(ChangeServiceCategoryStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeServiceCategoryStatusRequestDto request, CancellationToken cancellationToken)
    {
        var command = new ChangeServiceCategoryStatusCommand(id, request.IsActive);

        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }

}
