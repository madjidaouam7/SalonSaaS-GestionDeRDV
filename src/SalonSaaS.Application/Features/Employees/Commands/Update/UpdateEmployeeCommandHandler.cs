using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Commands.Update;

public sealed class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, UpdateEmployeeCommandResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeCommandHandler(ISalonContextService salonContext, IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateEmployeeCommandResponse> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        employee.Rename(request.FirstName);

        employee.UpdateInformation(request.LastName, request.PhoneNumber, request.Email, request.PhotoUrl, request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateEmployeeCommandResponse(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.PhoneNumber,
            employee.Email,
            employee.PhotoUrl,
            employee.Description,
            employee.IsActive,
            employee.CreatedAt);
    }
}
