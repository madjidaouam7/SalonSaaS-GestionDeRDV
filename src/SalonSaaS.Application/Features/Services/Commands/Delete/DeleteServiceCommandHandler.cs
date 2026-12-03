using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Common.Exceptions;

namespace SalonSaaS.Application.Features.Services.Commands.Delete;

public sealed class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommand>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceCommandHandler(IServiceRepository serviceRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant du service est invalide.");

        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Salon introuvable.");

        var service = await _serviceRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        var isUsed = await _serviceRepository.IsUsedInAppointmentAsync(service.Id, salonId.Value, cancellationToken);

        if (isUsed)
            throw new ConflictException("Ce service est déjà utilisé dans un ou plusieurs rendez-vous. Désactivez-le plutôt que de le supprimer.");

        _serviceRepository.Delete(service);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}