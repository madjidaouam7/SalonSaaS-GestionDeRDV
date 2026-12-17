using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Create;

public class CreateSalonClosureCommandHandler : IRequestHandler<CreateSalonClosureCommand, CreateSalonClosureResponse>
{
    private readonly ISalonClosureRepository _closureRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSalonClosureCommandHandler(ISalonClosureRepository closureRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _closureRepository = closureRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateSalonClosureResponse> Handle(CreateSalonClosureCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var hasOverlap = await _closureRepository.HasOverlapAsync(salonId.Value, request.StartDateTime, request.EndDateTime, null, cancellationToken);

        if (hasOverlap)
            throw new ConflictException("Cette fermeture chevauche une autre fermeture déjà configurée.");

        var closure = new SalonClosure(salonId.Value, request.StartDateTime, request.EndDateTime, request.Reason);

        await _closureRepository.AddAsync(closure, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateSalonClosureResponse(
            closure.Id,
            closure.StartDateTime,
            closure.EndDateTime,
            closure.Reason,
            SalonTimeZone.AsUtc(closure.CreatedAt));
    }
}