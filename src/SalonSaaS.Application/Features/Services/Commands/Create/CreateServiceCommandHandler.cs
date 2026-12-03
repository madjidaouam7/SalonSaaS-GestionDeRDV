using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.Services.Commands.Create;

public sealed class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, CreateServiceCommandResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _categoryRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IEmployeeServiceRepository _employeeServiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateServiceCommandHandler(ISalonContextService salonContext, IServiceCategoryRepository categoryRepository, IServiceRepository serviceRepository, IEmployeeServiceRepository employeeServiceRepository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _categoryRepository = categoryRepository;
        _serviceRepository = serviceRepository;
        _employeeServiceRepository = employeeServiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateServiceCommandResponse> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var category = await _categoryRepository.GetByIdAsync(request.ServiceCategoryId, salonId.Value, cancellationToken);

        if (category is null)
            throw new NotFoundException("La catégorie demandée est introuvable.");

        if (!category.IsActive)
            throw new ConflictException("Impossible de créer un service dans une catégorie désactivée.");

        var normalizedName = request.Name.Trim();

        var nameExists = await _serviceRepository.ExistsByNameAsync(salonId.Value, category.Id, normalizedName, null, cancellationToken);

        if (nameExists)
            throw new ConflictException("Un service portant ce nom existe déjà dans cette catégorie.");

        var service = new Service(salonId.Value, category.Id, request.Name, request.Description, request.Price, request.DurationMinutes);

        await _serviceRepository.AddAsync(service, cancellationToken);

        await _employeeServiceRepository.AssignToAllActiveEmployeesAsync(salonId.Value, service.Id, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateServiceCommandResponse(
            service.Id,
            service.ServiceCategoryId,
            service.Name,
            service.Description,
            service.Price,
            service.DurationMinutes,
            service.IsActive,
            service.CreatedAt);
    }
}