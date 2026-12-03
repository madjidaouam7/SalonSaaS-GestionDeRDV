
using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Delete;

public class DeleteSalonWorkingPeriodCommandHandler : IRequestHandler<DeleteSalonWorkingPeriodCommand>
{
    private readonly ISalonWorkingPeriodRepository _workingPeriodRepository;
    private readonly IEmployeeWorkingScheduleSynchronizer _scheduleSynchronizer;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSalonWorkingPeriodCommandHandler(ISalonWorkingPeriodRepository workingPeriodRepository, IEmployeeWorkingScheduleSynchronizer scheduleSynchronizer, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _workingPeriodRepository = workingPeriodRepository;
        _scheduleSynchronizer = scheduleSynchronizer;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteSalonWorkingPeriodCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ArgumentException("L'identifiant de la période est obligatoire.");

        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var workingPeriod = await _workingPeriodRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (workingPeriod is null)
            throw new NotFoundException("Période horaire introuvable.");

        _workingPeriodRepository.Delete(workingPeriod);

        var salonWorkingPeriods = await _workingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);

        var updatedSalonWorkingPeriods = salonWorkingPeriods
            .Where(x => x.Id != workingPeriod.Id)
            .ToList();

        await _scheduleSynchronizer.SynchronizeAsync(salonId.Value, updatedSalonWorkingPeriods, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
