using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.UploadPhoto;

public sealed record UploadEmployeePhotoCommand(
    Guid EmployeeId,
    Stream Content,
    string FileExtension,
    string PhotoUrl
) : IRequest;
