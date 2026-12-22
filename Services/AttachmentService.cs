using Microsoft.AspNetCore.Hosting;

namespace MVC_Demo05.Services;

public class AttachmentService : IAttachmentService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };
    private readonly string _root;
    private readonly ILogger<AttachmentService> _logger;
    public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
    {
        _root = environment.ContentRootPath;
        _logger = logger;
    }
    public async Task<string?> UploadAsync(Stream stream, string originalName, string folder, CancellationToken cancellationToken = default)
    {
        if (stream == null || !stream.CanRead || !stream.CanSeek || stream.Length <= 0 || stream.Length > MaxFileSize) return null;
        var extension = Path.GetExtension(Path.GetFileName(originalName)).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) return null;
        var directory = GetFolderPath(folder);
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        try
        {
            await using var destination = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew, FileAccess.Write, FileShare.Read, 81920, true);
            await stream.CopyToAsync(destination, cancellationToken);
            return fileName;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not save the uploaded attachment.");
            return null;
        }
    }
    public bool Delete(string fileName, string folder)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return false;
        var safeName = Path.GetFileName(fileName);
        if (!string.Equals(safeName, fileName, StringComparison.Ordinal)) return false;
        var path = Path.Combine(GetFolderPath(folder), safeName);
        try
        {
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not remove the attachment.");
            return false;
        }
    }
    public (Stream Stream, string ContentType)? GetFile(string fileName, string folder)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return null;
        var safeName = Path.GetFileName(fileName);
        if (!string.Equals(safeName, fileName, StringComparison.Ordinal)) return null;
        var path = Path.Combine(GetFolderPath(folder), safeName);
        if (!File.Exists(path)) return null;
        var extension = Path.GetExtension(safeName).ToLowerInvariant();
        var contentType = extension is ".jpg" or ".jpeg" ? "image/jpeg" : extension == ".png" ? "image/png" : "application/octet-stream";
        return (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), contentType);
    }
    private string GetFolderPath(string folder)
    {
        var safeFolder = new string(folder.Where(char.IsLetterOrDigit).ToArray());
        return Path.Combine(_root, "uploads", safeFolder);
    }
}
