using Microsoft.AspNetCore.Hosting;

namespace Servis360.DataAccess.Storage;

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _rootPath = Path.Combine(environment.ContentRootPath,"App_Data","Attachments");
    }

    public async Task SaveAsync(string storageKey,Stream content,CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_rootPath);

        var filePath = GetFilePath(storageKey);
        var tempPath = $"{filePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            await using (var fileStream = new FileStream(tempPath,FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await content.CopyToAsync(fileStream, cancellationToken);
            }

            File.Move(tempPath, filePath);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    public Task<Stream?> OpenReadAsync(string storageKey,CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = GetFilePath(storageKey);

        if (!File.Exists(filePath))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(filePath,FileMode.Open,FileAccess.Read,FileShare.Read,81920,FileOptions.Asynchronous | FileOptions.SequentialScan);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storageKey,CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = GetFilePath(storageKey);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    private string GetFilePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey) ||
            storageKey.Contains('/') ||
            storageKey.Contains('\\') ||
            storageKey.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Geçersiz dosya anahtarı.");
        }

        return Path.Combine(_rootPath, storageKey);
    }
}