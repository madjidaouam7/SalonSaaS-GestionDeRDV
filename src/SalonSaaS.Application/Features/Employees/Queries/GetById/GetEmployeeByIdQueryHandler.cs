using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Queries.GetById;

public sealed class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, GetEmployeeByIdResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQueryHandler(ISalonContextService salonContext, IEmployeeRepository employeeRepository)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
    }

    public async Task<GetEmployeeByIdResponse> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de l'employé est invalide.");

        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        return new GetEmployeeByIdResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.PhoneNumber,
            employee.Email,
            employee.PhotoUrl,
            employee.Description,
            employee.IsActive,
            employee.CreatedAt,
            employee.WorkingScheduleMode,
            employee.DaysOff.Select(dayOff => dayOff.DayOfWeek).ToArray());
    }
}
