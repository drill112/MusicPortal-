using Microsoft.EntityFrameworkCore;
using MusicPortal.DAL.Entities;
using MusicPortal.Repositories;
using MusicPortal.ViewModels;
using MusicPortal.ViewModels.DTO;

namespace MusicPortal.Services
{
    public class SongService : ISongService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SongService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<SongDto>> GetSongsAsync(
            int? genreId,
            string? sort,
            int page,
            int pageSize)
        {
            IQueryable<Song> query = _unitOfWork.Songs.Query();

            query = query.Include(s => s.Genre);

            if (genreId.HasValue)
                query = query.Where(s => s.GenreId == genreId.Value);

            query = sort switch
            {
                "title_asc" => query.OrderBy(s => s.Title),
                "title_desc" => query.OrderByDescending(s => s.Title),
                "date_asc" => query.OrderBy(s => s.UploadDate),
                _ => query.OrderByDescending(s => s.UploadDate)
            };

            var total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SongDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    GenreName = s.Genre!.Name,
                    UploadDate = s.UploadDate
                })
                .ToListAsync();

            return new PagedResult<SongDto>
            {
                Items = items,
                PageNumber = page,
                PageSize = pageSize,
                TotalItems = total
            };
        }
    }
}


