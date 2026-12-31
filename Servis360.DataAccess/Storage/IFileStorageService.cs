namespace Servis360.DataAccess.Storage;

public interface IFileStorageService
{
    Task SaveAsync(string storageKey,Stream content,CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string storageKey,CancellationToken cancellationToken = default);
    Task DeleteAsync(string storageKey,CancellationToken cancellationToken = default);
}