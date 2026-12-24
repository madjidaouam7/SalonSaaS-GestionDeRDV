namespace SalonSaaS.Application.Common.Interfaces;

public sealed record EmployeePhotoContent(Stream Content, string ContentType);

public interface IEmployeePhotoStorage
{
    Task<string> StoreAsync(
        Stream content,
        string fileExtension,
        CancellationToken cancellationToken);

    Task<EmployeePhotoContent?> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken);
}
