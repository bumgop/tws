namespace TWS.Web.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType, string subfolder, CancellationToken ct = default);
        Task<bool> DeleteFileAsync(string publicUrl, CancellationToken ct = default);
    }
}
