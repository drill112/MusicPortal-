using MusicPortal.ViewModels;
using MusicPortal.ViewModels.DTO;

namespace MusicPortal.Services
{
    public interface ISongService
    {
        Task<PagedResult<SongDto>> GetSongsAsync(
            int? genreId,
            string? sort,
            int page,
            int pageSize);
    }
}

