using MediatR;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Common.Exceptions;

namespace SalonSaaS.Application.Features.Services.Commands.Update;

public sealed class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IServiceCategoryRepository _serviceCategoryRepository;
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateServiceCommandHandler(IServiceRepository serviceRepository, IServiceCategoryRepository serviceCategoryRepository, ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _serviceCategoryRepository = serviceCategoryRepository;
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Salon introuvable.");

        var category = await _serviceCategoryRepository.GetByIdAsync(request.ServiceCategoryId, salonId.Value, cancellationToken);

        if (category is null)
            throw new NotFoundException("Catégorie introuvable.");

        if (!category.IsActive)
            throw new InvalidOperationException("Impossible d'affecter un service à une catégorie désactivée.");

        var service = await _serviceRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (service is null)
            throw new NotFoundException("Service introuvable.");

        var exists = await _serviceRepository.ExistsByNameAsync(salonId.Value, request.ServiceCategoryId, request.Name.Trim(), request.Id, cancellationToken);

        if (exists)
            throw new ConflictException("Un service portant ce nom existe déjà dans cette catégorie.");

        service.UpdateInformation(request.Name, request.Description, request.Price, request.DurationMinutes);

        service.ChangeCategory(request.ServiceCategoryId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}