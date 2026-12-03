using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.Employees.Commands.AssignService;

public class AssignServiceToEmployeeCommandHandler : IRequestHandler<AssignServiceToEmployeeCommand>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IEmployeeServiceRepository _employeeServiceRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public AssignServiceToEmployeeCommandHandler(IEmployeeRepository employeeRepository, IServiceRepository serviceRepository, IEmployeeServiceRepository employeeServiceRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _serviceRepository = serviceRepository;
        _employeeServiceRepository = employeeServiceRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AssignServiceToEmployeeCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("Employé introuvable.");

        var service = await _serviceRepository.GetByIdAsync(request.ServiceId, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        var alreadyAssigned = await _employeeServiceRepository.ExistsAsync(salonId.Value, employee.Id, service.Id, cancellationToken);

        if (alreadyAssigned)
            throw new ConflictException("Ce service est déjà attribué à cet employé.");

        var assignment = new EmployeeService(salonId.Value, employee.Id, service.Id);

        await _employeeServiceRepository.AddAsync(assignment, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}