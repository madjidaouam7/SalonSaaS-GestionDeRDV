using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.ChangeStatus;

public sealed class ChangeServiceCategoryStatusCommandHandler : IRequestHandler<ChangeServiceCategoryStatusCommand, ChangeServiceCategoryStatusResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeServiceCategoryStatusCommandHandler(ISalonContextService salonContext, IServiceCategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ChangeServiceCategoryStatusResponse> Handle(ChangeServiceCategoryStatusCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var category = await _repository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (category is null)
            throw new NotFoundException("La catégorie demandée est introuvable.");

        if (category.IsActive == request.IsActive)
            throw new ConflictException(
                request.IsActive
                    ? "La catégorie est déjà activée."
                    : "La catégorie est déjà désactivée.");

        if (request.IsActive)
            category.ActivateCategory();
        else
            category.DeactivateCategory();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ChangeServiceCategoryStatusResponse(
            category.Id,
            category.Name,
            category.IsActive);
    }
}