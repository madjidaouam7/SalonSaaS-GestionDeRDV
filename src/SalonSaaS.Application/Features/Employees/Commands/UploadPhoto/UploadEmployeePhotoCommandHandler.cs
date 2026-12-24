using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Commands.UploadPhoto;

public sealed class UploadEmployeePhotoCommandHandler
    : IRequestHandler<UploadEmployeePhotoCommand>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeePhotoStorage _photoStorage;
    private readonly IUnitOfWork _unitOfWork;

    public UploadEmployeePhotoCommandHandler(
        ISalonContextService salonContext,
        IEmployeeRepository employeeRepository,
        IEmployeePhotoStorage photoStorage,
        IUnitOfWork unitOfWork)
    {
        _salonContext = salonContext;
        _employeeRepository = employeeRepository;
        _photoStorage = photoStorage;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        UploadEmployeePhotoCommand request,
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

        var previousPhotoUrl = employee.PhotoUrl;
        var previousStorageKey = employee.PhotoStorageKey;
        var newStorageKey = await _photoStorage.StoreAsync(
            request.Content,
            request.FileExtension,
            cancellationToken);

        var changesSaved = false;
        try
        {
            employee.SetPhoto(request.PhotoUrl, newStorageKey);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            changesSaved = true;
        }
        finally
        {
            if (!changesSaved)
            {
                employee.SetPhoto(previousPhotoUrl, previousStorageKey);
                await _photoStorage.DeleteAsync(
                    newStorageKey,
                    CancellationToken.None);
            }
        }

        if (!string.IsNullOrWhiteSpace(previousStorageKey)
            && !string.Equals(previousStorageKey, newStorageKey, StringComparison.Ordinal))
        {
            await _photoStorage.DeleteAsync(
                previousStorageKey,
                CancellationToken.None);
        }
    }
}
