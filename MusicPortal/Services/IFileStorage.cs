using Microsoft.AspNetCore.Http;

namespace MusicPortal.Services
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(IFormFile file, string[] allowedExtensions);
        Task<bool> ExistsAsync(string path);
        Task<Stream> OpenReadAsync(string path);
        Task DeleteAsync(string path);
    }
}



