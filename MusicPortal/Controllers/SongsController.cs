using Microsoft.AspNetCore.Mvc;
using MusicPortal.Repositories;
using MusicPortal.Services;

namespace MusicPortal.Controllers
{
    public class SongsController : Controller
    {
        private readonly ISongService _songService;
        private readonly IUnitOfWork _unitOfWork;

        public SongsController(
            ISongService songService,
            IUnitOfWork unitOfWork)
        {
            _songService = songService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index(
            int? genreId,
            string? sort,
            int page = 1)
        {
            var result = await _songService.GetSongsAsync(
                genreId,
                sort,
                page,
                5);

            ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
            ViewBag.GenreId = genreId;
            ViewBag.Sort = sort;

            return View(result);
        }
    }
}
