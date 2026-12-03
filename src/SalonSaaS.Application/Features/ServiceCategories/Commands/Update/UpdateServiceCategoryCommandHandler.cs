using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Update;

public sealed class UpdateServiceCategoryCommandHandler : IRequestHandler<UpdateServiceCategoryCommand, UpdateServiceCategoryResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateServiceCategoryCommandHandler(ISalonContextService salonContext, IServiceCategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateServiceCategoryResponse> Handle(UpdateServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var category = await _repository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (category is null)
            throw new NotFoundException("La catégorie demandée est introuvable.");

        var normalizedName = request.Name.Trim();

        var nameExists = await _repository.ExistsByNameAsync(salonId.Value, normalizedName, category.Id, cancellationToken);

        if (nameExists)
            throw new ConflictException("Une catégorie portant ce nom existe déjà dans votre salon.");

        category.Rename(request.Name);
        category.ChangeDisplayOrder(request.DisplayOrder);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateServiceCategoryResponse(
            category.Id,
            category.Name,
            category.DisplayOrder,
            category.IsActive,
            category.CreatedAt);
    }
}