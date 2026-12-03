using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Salons.Commands.Update;

public sealed class UpdateSalonCommandHandler : IRequestHandler<UpdateSalonCommand>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSalonCommandHandler(ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSalonCommand request, CancellationToken cancellationToken)
    {
        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon n'est associé à cet utilisateur.");

        salon.Rename(request.Name);

        salon.UpdateContactInformation(request.PhoneNumber, request.Email, request.Address, request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}