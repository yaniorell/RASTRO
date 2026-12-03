using Rastro.API.Shared.Exceptions;
using Rastro.API.Shared.Interfaces;

namespace Rastro.API.Modules.Citizens.Services;

public sealed class LocalReportEvidenceStorage(
    IHostEnvironment hostEnvironment,
    IConfiguration configuration,
    IDateTimeProvider dateTimeProvider) : IReportEvidenceStorage
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly Dictionary<string, string> AllowedExtensionsByMime = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp"
    };

    private string RootPath
    {
        get
        {
            var configured = configuration["CitizenStorage:ReportsRootPath"];
            var raw = string.IsNullOrWhiteSpace(configured)
                ? Path.Combine(hostEnvironment.ContentRootPath, "App_Data", "uploads", "reports")
                : configured;
            return Path.GetFullPath(raw);
        }
    }

    public async Task<StoredEvidenceFile> SaveImageAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length <= 0)
        {
            throw new BadRequestException("Debes adjuntar un archivo de imagen válido.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new BadRequestException("La imagen excede el tamaño máximo permitido de 5 MB.");
        }

        var declaredMime = file.ContentType?.Trim() ?? string.Empty;
        if (!AllowedExtensionsByMime.ContainsKey(declaredMime))
        {
            throw new BadRequestException("Solo se permiten imágenes en formato JPEG, PNG o WebP.");
        }

        await using var inputStream = file.OpenReadStream();
        var header = new byte[12];
        var readCount = await inputStream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        var detectedMime = DetectImageMimeType(header.AsSpan(0, readCount));
        if (detectedMime is null || !string.Equals(detectedMime, declaredMime, StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("El contenido del archivo no corresponde a una imagen JPEG, PNG o WebP válida.");
        }

        inputStream.Position = 0;

        var now = dateTimeProvider.UtcNow;
        var extension = AllowedExtensionsByMime[detectedMime];
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var relativeFolder = Path.Combine(now.ToString("yyyy"), now.ToString("MM"));
        var storageKey = Path.Combine(relativeFolder, storedFileName).Replace('\\', '/');
        var fullPath = ResolveSafePath(storageKey);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using (var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await inputStream.CopyToAsync(output, cancellationToken);
        }

        var safeOriginalName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(safeOriginalName))
        {
            safeOriginalName = storedFileName;
        }
        else if (safeOriginalName.Length > 255)
        {
            safeOriginalName = safeOriginalName[^255..];
        }

        return new StoredEvidenceFile(
            storedFileName,
            safeOriginalName,
            detectedMime,
            file.Length,
            storageKey);
    }

    public Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storageKey);
        if (!File.Exists(fullPath))
        {
            throw new NotFoundException("El archivo de evidencia no se encuentra disponible.");
        }

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        return Task.FromResult(stream);
    }

    public Task DeleteIfExistsAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storageKey);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string ResolveSafePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
        {
            throw new BadRequestException("Clave de almacenamiento inválida.");
        }

        var root = RootPath;
        var rootWithSeparator = root.EndsWith(Path.DirectorySeparatorChar)
            ? root
            : root + Path.DirectorySeparatorChar;
        var normalizedRelative = storageKey.Replace('/', Path.DirectorySeparatorChar);
        var combined = Path.GetFullPath(Path.Combine(root, normalizedRelative));

        if (!combined.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("Ruta de almacenamiento no permitida.");
        }

        return combined;
    }

    public static string? DetectImageMimeType(ReadOnlySpan<byte> header)
    {
        if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return "image/jpeg";
        }

        if (header.Length >= 8 &&
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
            header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
        {
            return "image/png";
        }

        if (header.Length >= 12 &&
            header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
            header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P')
        {
            return "image/webp";
        }

        return null;
    }
}
