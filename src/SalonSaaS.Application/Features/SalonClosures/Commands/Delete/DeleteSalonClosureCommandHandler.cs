using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.SalonClosures.Commands.Delete;

public class DeleteSalonClosureCommandHandler : IRequestHandler<DeleteSalonClosureCommand>
{
    private readonly ISalonClosureRepository _salonClosureRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSalonClosureCommandHandler(ISalonClosureRepository salonClosureRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _salonClosureRepository = salonClosureRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteSalonClosureCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de la fermeture est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var closure = await _salonClosureRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (closure is null)
            throw new NotFoundException("La fermeture demandée est introuvable.");

        _salonClosureRepository.Delete(closure);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}