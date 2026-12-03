using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Queries.GetByService;

public class GetEmployeesByServiceQueryHandler : IRequestHandler<GetEmployeesByServiceQuery, GetEmployeesByServiceResponse>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly ISalonContextService _salonContext;

    public GetEmployeesByServiceQueryHandler(IEmployeeRepository employeeRepository, IServiceRepository serviceRepository, ISalonContextService salonContext)
    {
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _salonContext = salonContext;
    }

    public async Task<GetEmployeesByServiceResponse> Handle(GetEmployeesByServiceQuery request, CancellationToken cancellationToken)
    {
        if (request.ServiceId == Guid.Empty)
            throw new ArgumentException("L'identifiant du service est obligatoire.");

        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        // Vérifier que le service appartient au salon.
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        if (!service.IsActive)
            throw new ConflictException("Ce service est désactivé.");

        // Récupérer uniquement les employés actifs assignés à ce service.
        var employees = await _employeeRepository.GetByServiceAsync(service.Id, salonId.Value, cancellationToken);

        var result = employees.Select(employee => new EmployeeByServiceDto(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.PhoneNumber,
            employee.Email,
            employee.PhotoUrl,
            employee.Description,
            employee.IsActive
        )).ToList();

        return new GetEmployeesByServiceResponse(result);
    }
}