namespace MVC_Demo05.Services;

public interface IAttachmentService
{
    Task<string?> UploadAsync(Stream stream, string originalName, string folder, CancellationToken cancellationToken = default);
    bool Delete(string fileName, string folder);
    (Stream Stream, string ContentType)? GetFile(string fileName, string folder);
}
