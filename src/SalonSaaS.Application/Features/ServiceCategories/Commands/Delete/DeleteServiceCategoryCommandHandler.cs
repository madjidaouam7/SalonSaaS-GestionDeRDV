using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Delete;

public sealed class DeleteServiceCategoryCommandHandler : IRequestHandler<DeleteServiceCategoryCommand>
{
    private readonly ISalonContextService _salonContext;
    private readonly IServiceCategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceCategoryCommandHandler(ISalonContextService salonContext, IServiceCategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var category = await _repository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (category is null)
            throw new NotFoundException("La catégorie demandée est introuvable.");

        _repository.Delete(category);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}