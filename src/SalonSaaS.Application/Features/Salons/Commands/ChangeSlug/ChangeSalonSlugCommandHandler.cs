using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangeSlug;

public sealed class ChangeSalonSlugCommandHandler : IRequestHandler<ChangeSalonSlugCommand>
{
    private readonly ISalonContextService _salonContextService;
    private readonly ISalonRepository _salonRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeSalonSlugCommandHandler(ISalonContextService salonContextService, ISalonRepository salonRepository, IUnitOfWork unitOfWork)
    {
        _salonContextService = salonContextService;
        _salonRepository = salonRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ChangeSalonSlugCommand request, CancellationToken cancellationToken)
    {
        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon n'est associé à cet utilisateur.");

        var newSlug = request.Slug.Trim().ToLowerInvariant();

        if (salon.Slug == newSlug)
            throw new ConflictException("Ce sous-domaine est déjà utilisé par votre salon.");

        var slugExists = await _salonRepository.SlugExistsAsync(newSlug, salon.Id, cancellationToken);

        if (slugExists)
            throw new ConflictException("Ce sous-domaine est déjà utilisé par un autre salon.");

        salon.ChangeSlug(newSlug);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}