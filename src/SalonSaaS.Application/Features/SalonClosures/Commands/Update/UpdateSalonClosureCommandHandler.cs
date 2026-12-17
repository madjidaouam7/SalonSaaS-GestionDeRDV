using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Update;

public class UpdateSalonClosureCommandHandler : IRequestHandler<UpdateSalonClosureCommand, UpdateSalonClosureResponse>
{
    private readonly ISalonClosureRepository _salonClosureRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSalonClosureCommandHandler(ISalonClosureRepository salonClosureRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _salonClosureRepository = salonClosureRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateSalonClosureResponse> Handle(UpdateSalonClosureCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var closure = await _salonClosureRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (closure is null)
            throw new NotFoundException("La fermeture demandée est introuvable.");

        var hasOverlap = await _salonClosureRepository.HasOverlapAsync(salonId.Value, request.StartDateTime, request.EndDateTime, closure.Id, cancellationToken);

        if (hasOverlap)
            throw new ConflictException("Cette période chevauche une autre fermeture déjà enregistrée.");

        closure.UpdateTimeOff(request.StartDateTime, request.EndDateTime, request.Reason);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateSalonClosureResponse(
            closure.Id,
            closure.StartDateTime,
            closure.EndDateTime,
            closure.Reason,
            SalonTimeZone.AsUtc(closure.CreatedAt));
    }
}