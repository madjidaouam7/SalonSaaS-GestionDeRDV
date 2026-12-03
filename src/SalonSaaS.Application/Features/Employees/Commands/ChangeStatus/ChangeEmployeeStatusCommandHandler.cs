using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Commands.ChangeStatus;

public sealed class ChangeEmployeeStatusCommandHandler : IRequestHandler<ChangeEmployeeStatusCommand>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeEmployeeStatusCommandHandler(ISalonContextService salonContext, IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ChangeEmployeeStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de l'employé est invalide.");

        var salonId = await _salonContext.GetCurrentSalonIdAsync( cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        if (employee.IsActive == request.IsActive)
            throw new ConflictException(
                request.IsActive
                    ? "L'employé est déjà activé."
                    : "L'employé est déjà désactivé.");

        if (request.IsActive)
            employee.Activate();
        else
            employee.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
