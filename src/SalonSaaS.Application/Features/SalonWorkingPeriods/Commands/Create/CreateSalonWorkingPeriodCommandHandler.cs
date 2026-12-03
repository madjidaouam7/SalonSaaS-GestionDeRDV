using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Create;

public sealed class CreateSalonWorkingPeriodCommandHandler : IRequestHandler<CreateSalonWorkingPeriodCommand, IReadOnlyCollection<CreateSalonWorkingPeriodResponse>>
{
    private readonly ISalonWorkingPeriodRepository _workingPeriodRepository;
    private readonly IEmployeeWorkingScheduleSynchronizer _scheduleSynchronizer;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSalonWorkingPeriodCommandHandler(ISalonWorkingPeriodRepository workingPeriodRepository, IEmployeeWorkingScheduleSynchronizer scheduleSynchronizer, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _workingPeriodRepository = workingPeriodRepository;
        _scheduleSynchronizer = scheduleSynchronizer;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyCollection<CreateSalonWorkingPeriodResponse>> Handle(CreateSalonWorkingPeriodCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        foreach (var day in request.DaysOfWeek)
        {
            var hasOverlap = await _workingPeriodRepository.HasOverlapAsync(salonId.Value, day, request.StartTime, request.EndTime, null, cancellationToken);

            if (hasOverlap)
                throw new ConflictException($"Cette période chevauche un autre horaire déjà configuré pour {day}.");
        }

        var workingPeriods = request.DaysOfWeek
            .Select(day => new SalonWorkingPeriod(salonId.Value, day, request.StartTime, request.EndTime))
            .ToList();

        var existingPeriods = await _workingPeriodRepository.GetAllAsync(salonId.Value, cancellationToken);

        foreach (var workingPeriod in workingPeriods)
            await _workingPeriodRepository.AddAsync(workingPeriod, cancellationToken);

        var updatedSalonWorkingPeriods = existingPeriods
            .Concat(workingPeriods)
            .ToList();

        await _scheduleSynchronizer.SynchronizeAsync(salonId.Value, updatedSalonWorkingPeriods, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return workingPeriods.Select(workingPeriod => new CreateSalonWorkingPeriodResponse(
            workingPeriod.Id,
            workingPeriod.DayOfWeek,
            workingPeriod.StartTime,
            workingPeriod.EndTime
        )).ToList();
    }
}