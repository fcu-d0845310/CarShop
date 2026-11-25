namespace CarShop.Infrastructure.Storage
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(Stream content, string extension, CancellationToken ct);
        Task DeleteAsync(string url, CancellationToken ct);
    }
}
