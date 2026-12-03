using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Commands.Delete;

public class DeleteEmployeeTimeOffCommandHandler : IRequestHandler<DeleteEmployeeTimeOffCommand>
{
    private readonly IEmployeeTimeOffRepository _timeOffRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEmployeeTimeOffCommandHandler(IEmployeeTimeOffRepository timeOffRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _timeOffRepository = timeOffRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteEmployeeTimeOffCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var timeOff = await _timeOffRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (timeOff is null || timeOff.EmployeeId != request.EmployeeId)
            throw new NotFoundException("L'absence demandée est introuvable.");

        _timeOffRepository.Delete(timeOff);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
