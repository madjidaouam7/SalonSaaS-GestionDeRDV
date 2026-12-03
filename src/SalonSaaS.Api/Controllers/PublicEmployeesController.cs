using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Features.Employees.Queries.GetAll;
using SalonSaaS.Application.Features.Employees.Queries.GetByService;

namespace SalonSaaS.Api.Controllers;

[ApiController]
[Route("api/public/employees")]
[AllowAnonymous]
public sealed class PublicEmployeesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ISalonContextService _salonContext;

    public PublicEmployeesController(ISender sender, ISalonContextService salonContext)
    {
        _sender = sender;
        _salonContext = salonContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<PublicEmployeeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        [FromHeader(Name = "X-Salon-Slug")] string? salonSlug,
        CancellationToken cancellationToken)
    {
        var contextError = await ValidatePublicContextAsync(salonSlug, cancellationToken);
        if (contextError is not null)
            return contextError;

        var employees = await _sender.Send(new GetAllEmployeesQuery(), cancellationToken);

        var response = employees
            .Where(employee => employee.IsActive)
            .Select(ToPublicResponse)
            .ToList();

        return Ok(response);
    }

    [HttpGet("by-service/{serviceId:guid}")]
    [ProducesResponseType(typeof(PublicEmployeesByServiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetByService(
        Guid serviceId,
        [FromHeader(Name = "X-Salon-Slug")] string? salonSlug,
        CancellationToken cancellationToken)
    {
        var contextError = await ValidatePublicContextAsync(salonSlug, cancellationToken);
        if (contextError is not null)
            return contextError;

        var result = await _sender.Send(new GetEmployeesByServiceQuery(serviceId), cancellationToken);

        var response = new PublicEmployeesByServiceResponse(
            result.Employees
                .Where(employee => employee.IsActive)
                .Select(ToPublicResponse)
                .ToList());

        return Ok(response);
    }

    private async Task<IActionResult?> ValidatePublicContextAsync(
        string? salonSlug,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(salonSlug))
            return BadRequest("Le header X-Salon-Slug est obligatoire.");

        if (User.Identity?.IsAuthenticated == true)
            return Unauthorized();

        var salon = await _salonContext.GetCurrentSalonAsync(cancellationToken);
        return salon?.CanAcceptOnlineBookings == true ? null : NotFound();
    }

    private static PublicEmployeeResponse ToPublicResponse(
        GetAllEmployeesResponse employee) =>
        new(employee.Id, employee.FirstName, employee.LastName, employee.PhotoUrl, employee.Description);

    private static PublicEmployeeResponse ToPublicResponse(
        EmployeeByServiceDto employee) =>
        new(employee.Id, employee.FirstName, employee.LastName, employee.PhotoUrl, employee.Description);
}

public sealed record PublicEmployeeResponse(
    Guid Id,
    string FirstName,
    string? LastName,
    string? PhotoUrl,
    string? Description);

public sealed record PublicEmployeesByServiceResponse(
    IReadOnlyCollection<PublicEmployeeResponse> Employees);
