using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Common.Exceptions;

namespace SalonSaaS.Application.Features.Services.Commands.ChangeStatus;

public sealed class ChangeServiceStatusCommandHandler : IRequestHandler<ChangeServiceStatusCommand>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeServiceStatusCommandHandler(IServiceRepository serviceRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ChangeServiceStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant du service est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Salon introuvable.");

        var service = await _serviceRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        if (service.IsActive == request.IsActive)
            throw new ConflictException(
                request.IsActive
                    ? "La catégorie est déjà activée."
                    : "La catégorie est déjà désactivée.");

        if (request.IsActive)
            service.Activate();
        else
            service.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}