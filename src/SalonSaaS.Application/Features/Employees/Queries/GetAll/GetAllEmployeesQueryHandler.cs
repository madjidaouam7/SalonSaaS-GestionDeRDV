using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Queries.GetAll;

public sealed class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, IReadOnlyCollection<GetAllEmployeesResponse>>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;

    public GetAllEmployeesQueryHandler(ISalonContextService salonContext, IEmployeeRepository employeeRepository)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyCollection<GetAllEmployeesResponse>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employees = await _employeeRepository.GetAllAsync(salonId.Value, cancellationToken);

        return employees.Select(employee =>
            new GetAllEmployeesResponse(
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
                employee.DaysOff.Select(dayOff => dayOff.DayOfWeek).ToArray()
            )).ToList();
    }
}
