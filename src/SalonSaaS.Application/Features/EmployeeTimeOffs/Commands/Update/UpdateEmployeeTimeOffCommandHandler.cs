using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Update;

public class UpdateEmployeeTimeOffCommandHandler : IRequestHandler<UpdateEmployeeTimeOffCommand, UpdateEmployeeTimeOffResponse>
{
    private readonly IEmployeeTimeOffRepository _timeOffRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeTimeOffCommandHandler(IEmployeeTimeOffRepository timeOffRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _timeOffRepository = timeOffRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateEmployeeTimeOffResponse> Handle(UpdateEmployeeTimeOffCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var timeOff = await _timeOffRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (timeOff is null || timeOff.EmployeeId != request.EmployeeId)
            throw new NotFoundException("L'absence demandée est introuvable.");

        var hasOverlap = await _timeOffRepository.HasOverlapAsync(salonId.Value, request.EmployeeId, request.StartDateTime, request.EndDateTime, timeOff.Id, cancellationToken);

        if (hasOverlap)
            throw new ConflictException("Cette absence chevauche une autre absence déjà enregistrée pour cet employé.");

        timeOff.UpdateClosure(request.StartDateTime, request.EndDateTime, request.Reason);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateEmployeeTimeOffResponse(
            timeOff.Id,
            timeOff.EmployeeId,
            timeOff.StartDateTime,
            timeOff.EndDateTime,
            timeOff.Reason,
            SalonTimeZone.AsUtc(timeOff.CreatedAt)
        );
    }
}
