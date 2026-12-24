using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Employees.Commands.DeletePhoto;

public sealed class DeleteEmployeePhotoCommandHandler
    : IRequestHandler<DeleteEmployeePhotoCommand>
{
    private readonly ISalonContextService _salonContext;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeePhotoStorage _photoStorage;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEmployeePhotoCommandHandler(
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
        DeleteEmployeePhotoCommand request,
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

        var storageKey = employee.PhotoStorageKey;
        if (!string.IsNullOrWhiteSpace(storageKey))
        {
            using var backup = new MemoryStream();
            string? backupExtension = null;

            var storedPhoto = await _photoStorage.OpenReadAsync(
                storageKey,
                cancellationToken);

            if (storedPhoto is not null)
            {
                backupExtension = GetExtension(storedPhoto.ContentType);
                await using (storedPhoto.Content)
                {
                    await storedPhoto.Content.CopyToAsync(
                        backup,
                        cancellationToken);
                }
            }

            await _photoStorage.DeleteAsync(storageKey, cancellationToken);

            var previousPhotoUrl = employee.PhotoUrl;
            var changesSaved = false;
            try
            {
                employee.SetPhoto(null, null);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                changesSaved = true;
            }
            finally
            {
                if (!changesSaved && backupExtension is not null)
                {
                    backup.Position = 0;
                    var restoredStorageKey = await _photoStorage.StoreAsync(
                        backup,
                        backupExtension,
                        CancellationToken.None);

                    employee.SetPhoto(previousPhotoUrl, restoredStorageKey);
                    await _unitOfWork.SaveChangesAsync(CancellationToken.None);
                }
            }

            return;
        }

        employee.SetPhoto(null, null);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string GetExtension(string contentType) =>
        contentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => throw new InvalidOperationException(
                "Le type de contenu de la photo stockée n'est pas pris en charge.")
        };
}
