namespace MusicPortal.Services
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly IWebHostEnvironment _env;

        public LocalFileStorage(IWebHostEnvironment env) => _env = env;

        public async Task<string> SaveAsync(IFormFile file, string[] allowedExtensions)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                throw new InvalidOperationException("Unsupported file type.");

            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);

            var unique = $"{Guid.NewGuid():N}{ext}";
            var phys = Path.Combine(uploads, unique);

            using var stream = new FileStream(phys, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{unique}";
        }

        public Task<bool> ExistsAsync(string path)
        {
            var phys = Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            return Task.FromResult(File.Exists(phys));
        }

        public Task<Stream> OpenReadAsync(string path)
        {
            var phys = Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            return Task.FromResult<Stream>(File.OpenRead(phys));
        }

        public Task DeleteAsync(string path)
        {
            var phys = Path.Combine(_env.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(phys)) File.Delete(phys);
            return Task.CompletedTask;
        }
    }
}

