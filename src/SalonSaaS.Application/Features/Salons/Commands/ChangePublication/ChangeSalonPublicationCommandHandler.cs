using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Salons.Commands.ChangePublication;

public sealed class ChangeSalonPublicationCommandHandler : IRequestHandler<ChangeSalonPublicationCommand>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeSalonPublicationCommandHandler(ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ChangeSalonPublicationCommand request, CancellationToken cancellationToken)
    {
        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon n'est associé à cet utilisateur.");

        if (request.IsPublished)
            salon.Publish();
        else
            salon.Unpublish();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}