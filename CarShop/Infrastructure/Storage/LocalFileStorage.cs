namespace CarShop.Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public LocalFileStorage(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public Task DeleteAsync(string url, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct)
        {
            var storagePath = _webHostEnvironment.WebRootPath;//wwwroot路徑

            string year = DateTime.UtcNow.ToString("yyyy");
            string month = DateTime.UtcNow.ToString("MM");
            string folder = Path.Combine(storagePath, "uploads" ,year, month);
            Directory.CreateDirectory(folder);//建立資料夾

            string fileName = $"{Guid.NewGuid()}{extension}";

            string fullPath = Path.Combine(folder, fileName);
            await using var fileStream = new FileStream(fullPath, FileMode.CreateNew);//建新檔案
            await content.CopyToAsync(fileStream, ct);//上船內容複製

            return $"/uploads/{year}/{month}/{fileName}";
        }
    }
}
