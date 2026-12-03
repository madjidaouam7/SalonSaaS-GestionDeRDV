using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Commands.SetDayOff;

public sealed class SetEmployeeDayOffCommandHandler : IRequestHandler<SetEmployeeDayOffCommand, SetEmployeeDayOffResponse>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SetEmployeeDayOffCommandHandler(
        ISalonContextService salonContext,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SetEmployeeDayOffResponse> Handle(
        SetEmployeeDayOffCommand request,
        CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (salonId is null || salonId == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var employee = await _employeeRepository.GetByIdAsync(
            request.EmployeeId,
            salonId.Value,
            cancellationToken);

        if (employee is null)
            throw new NotFoundException("L'employé demandé est introuvable.");

        employee.SetDayOff(request.DayOfWeek, request.IsDayOff);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new SetEmployeeDayOffResponse(
            employee.DaysOff
                .Select(dayOff => dayOff.DayOfWeek)
                .OrderBy(day => day)
                .ToArray());
    }
}
