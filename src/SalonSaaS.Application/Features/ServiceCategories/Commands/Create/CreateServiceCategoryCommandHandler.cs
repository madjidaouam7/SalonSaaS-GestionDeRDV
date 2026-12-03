using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Create;

public sealed class CreateServiceCategoryCommandHandler : IRequestHandler<CreateServiceCategoryCommand, CreateServiceCategoryResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateServiceCategoryCommandHandler(ISalonContextService salonContext, IServiceCategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateServiceCategoryResponse> Handle(CreateServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");
        }

        var name = request.Name.Trim();

        var alreadyExists = await _repository.ExistsByNameAsync(salonId.Value, request.Name.Trim(), null, cancellationToken);

        if (alreadyExists)
        {
            throw new ConflictException("Une catégorie portant ce nom existe déjà dans votre salon.");
        }

        var category = new ServiceCategory(salonId.Value, request.Name, request.DisplayOrder);

        await _repository.AddAsync(category, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateServiceCategoryResponse(category.Id, category.Name, category.DisplayOrder, category.IsActive, category.CreatedAt);
    }
}
