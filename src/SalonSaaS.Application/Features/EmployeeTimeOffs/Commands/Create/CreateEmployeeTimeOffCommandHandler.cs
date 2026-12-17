using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Create;

public class CreateEmployeeTimeOffCommandHandler : IRequestHandler<CreateEmployeeTimeOffCommand, CreateEmployeeTimeOffResponse>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeTimeOffRepository _timeOffRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeTimeOffCommandHandler(IEmployeeRepository employeeRepository, IEmployeeTimeOffRepository timeOffRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _timeOffRepository = timeOffRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateEmployeeTimeOffResponse> Handle(CreateEmployeeTimeOffCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, salonId.Value, cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        var hasOverlap = await _timeOffRepository.HasOverlapAsync(salonId.Value, employee.Id, request.StartDateTime, request.EndDateTime, null, cancellationToken);

        if (hasOverlap)
            throw new ConflictException("Cette absence chevauche une autre absence déjà enregistrée pour cet employé.");

        var timeOff = new EmployeeTimeOff(salonId.Value, employee.Id, request.StartDateTime, request.EndDateTime, request.Reason);

        await _timeOffRepository.AddAsync(timeOff, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateEmployeeTimeOffResponse(
            timeOff.Id,
            timeOff.EmployeeId,
            timeOff.StartDateTime,
            timeOff.EndDateTime,
            timeOff.Reason,
            SalonTimeZone.AsUtc(timeOff.CreatedAt));
    }
}
