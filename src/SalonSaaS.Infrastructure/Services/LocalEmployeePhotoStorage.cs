using System.Buffers;
using Microsoft.AspNetCore.StaticFiles;
using SalonSaaS.Application.Common.Interfaces;
using SkiaSharp;

namespace SalonSaaS.Infrastructure.Services;

public sealed class LocalEmployeePhotoStorage : IEmployeePhotoStorage
{
    private const long MaximumPhotoSizeBytes = 5 * 1024 * 1024;
    private const long MaximumPixelCount = 16_000_000;
    private const int MaximumImageSide = 8_192;
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

    private readonly string _storageDirectory;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider = new();

    public LocalEmployeePhotoStorage(string? storagePath)
    {
        var path = string.IsNullOrWhiteSpace(storagePath)
            ? Path.Combine(AppContext.BaseDirectory, "App_Data", "employee-photos")
            : storagePath;

        _storageDirectory = Path.GetFullPath(path);
        Directory.CreateDirectory(_storageDirectory);
    }

    public async Task<string> StoreAsync(
        Stream content,
        string fileExtension,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);

        var extension = NormalizeExtension(fileExtension);
        var storageKey = $"{Guid.NewGuid():N}{extension}";
        var temporaryPath = Path.Combine(_storageDirectory, $"{Guid.NewGuid():N}.tmp");
        var destinationPath = GetPath(storageKey);
        var buffer = new byte[81920];

        try
        {
            await using (var destination = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                buffer.Length,
                FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                long totalBytes = 0;
                int bytesRead;

                while ((bytesRead = await content.ReadAsync(
                    buffer.AsMemory(),
                    cancellationToken)) > 0)
                {
                    totalBytes += bytesRead;
                    if (totalBytes > MaximumPhotoSizeBytes)
                    {
                        throw new InvalidDataException(
                            "La photo dépasse la taille maximale de 5 Mo.");
                    }

                    await destination.WriteAsync(
                        buffer.AsMemory(0, bytesRead),
                        cancellationToken);
                }

                if (totalBytes == 0)
                    throw new InvalidDataException("Le fichier photo est vide.");
            }

            ValidateImage(temporaryPath, extension);
            File.Move(temporaryPath, destinationPath);
            return storageKey;
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    public Task<EmployeePhotoContent?> OpenReadAsync(
        string storageKey,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var path = GetPath(storageKey);

        try
        {
            var stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            if (!_contentTypeProvider.TryGetContentType(path, out var contentType))
            {
                stream.Dispose();
                throw new InvalidOperationException(
                    "Le type de contenu de la photo est inconnu.");
            }

            return Task.FromResult<EmployeePhotoContent?>(
                new EmployeePhotoContent(stream, contentType));
        }
        catch (FileNotFoundException)
        {
            return Task.FromResult<EmployeePhotoContent?>(null);
        }
        catch (DirectoryNotFoundException)
        {
            return Task.FromResult<EmployeePhotoContent?>(null);
        }
    }

    public Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(GetPath(storageKey));
        return Task.CompletedTask;
    }

    private string GetPath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
            throw new ArgumentException("La clé de stockage est obligatoire.", nameof(storageKey));

        var extension = Path.GetExtension(storageKey);
        var fileName = Path.GetFileNameWithoutExtension(storageKey);

        if (!AllowedExtensions.Contains(extension)
            || !Guid.TryParseExact(fileName, "N", out var id)
            || !string.Equals(storageKey, $"{id:N}{extension.ToLowerInvariant()}", StringComparison.Ordinal))
        {
            throw new ArgumentException("La clé de stockage est invalide.", nameof(storageKey));
        }

        return Path.Combine(_storageDirectory, storageKey);
    }

    private static string NormalizeExtension(string fileExtension)
    {
        if (string.IsNullOrWhiteSpace(fileExtension))
            throw new ArgumentException("L'extension du fichier est obligatoire.", nameof(fileExtension));

        var extension = fileExtension.StartsWith('.')
            ? fileExtension.ToLowerInvariant()
            : $".{fileExtension.ToLowerInvariant()}";

        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Le format de photo n'est pas pris en charge.", nameof(fileExtension));

        return extension;
    }

    private static void ValidateImage(string path, string extension)
    {
        using var codec = SKCodec.Create(path, out var codecResult);
        if (codec is null || codecResult != SKCodecResult.Success)
            throw new InvalidDataException("Le fichier n'est pas une image valide.");

        var expectedFormat = extension switch
        {
            ".jpg" or ".jpeg" => SKEncodedImageFormat.Jpeg,
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,
            _ => throw new InvalidDataException("Le format de photo n'est pas pris en charge.")
        };

        if (codec.EncodedFormat != expectedFormat)
            throw new InvalidDataException("L'extension ne correspond pas au format réel de l'image.");

        var imageInfo = codec.Info;
        var pixelCount = (long)imageInfo.Width * imageInfo.Height;
        if (imageInfo.Width <= 0
            || imageInfo.Height <= 0
            || imageInfo.Width > MaximumImageSide
            || imageInfo.Height > MaximumImageSide
            || pixelCount > MaximumPixelCount)
        {
            throw new InvalidDataException(
                "Les dimensions de la photo dépassent les limites autorisées.");
        }

        var decodedInfo = new SKImageInfo(
            imageInfo.Width,
            imageInfo.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Unpremul);
        var pixelBufferLength = checked((int)(pixelCount * 4));
        var pixelBuffer = ArrayPool<byte>.Shared.Rent(pixelBufferLength);

        try
        {
            if (codec.GetPixels(decodedInfo, pixelBuffer) != SKCodecResult.Success)
                throw new InvalidDataException("Le fichier image est incomplet ou endommagé.");
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(pixelBuffer, clearArray: true);
        }
    }
}
