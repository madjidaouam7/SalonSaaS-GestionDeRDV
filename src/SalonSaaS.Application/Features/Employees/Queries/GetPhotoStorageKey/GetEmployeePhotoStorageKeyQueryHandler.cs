using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Queries.GetPhotoStorageKey;

public sealed class GetEmployeePhotoStorageKeyQueryHandler
    : IRequestHandler<GetEmployeePhotoStorageKeyQuery, string?>
{
    private readonly ISalonRepository _salonRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeePhotoStorageKeyQueryHandler(
        ISalonRepository salonRepository,
        IEmployeeRepository employeeRepository)
    {
        _salonRepository = salonRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<string?> Handle(
        GetEmployeePhotoStorageKeyQuery request,
        CancellationToken cancellationToken)
    {
        if (request.EmployeeId == Guid.Empty || request.SalonId == Guid.Empty)
            return null;

        var salon = await _salonRepository.GetByIdAsync(request.SalonId, cancellationToken);

        if (salon?.CanAcceptOnlineBookings != true)
            return null;

        var employee = await _employeeRepository.GetByIdAsync(
            request.EmployeeId,
            salon.Id,
            cancellationToken);

        return employee?.IsActive == true
            ? employee.PhotoStorageKey
            : null;
    }
}
