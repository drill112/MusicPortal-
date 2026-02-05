using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicPortal.DAL.Entities;
using MusicPortal.Repositories;
using MusicPortal.Services;
using MusicPortal.ViewModels;
using MusicPortal.ViewModels.DTO;

namespace MusicPortal.Controllers
{
    [Authorize]
    public class SongsController : Controller
    {
        private readonly ISongService _songService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorage _fileStorage;

        public SongsController(
            ISongService songService,
            IUnitOfWork unitOfWork,
            IFileStorage fileStorage)
        {
            _songService = songService;
            _unitOfWork = unitOfWork;
            _fileStorage = fileStorage;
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

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SongUploadViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
                return View(model);
            }

            var filePath = await _fileStorage.SaveAsync(
                model.File,
                new[] { ".mp3" });

            var song = new Song
            {
                Title = model.Title,
                GenreId = model.GenreId,
                FilePath = filePath,
                UploadDate = DateTime.UtcNow
            };

            await _unitOfWork.Songs.AddAsync(song);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Download(int id)
        {
            var song = await _unitOfWork.Songs.GetByIdAsync(id);
            if (song == null || string.IsNullOrEmpty(song.FilePath))
                return NotFound();

            var stream = await _fileStorage.OpenReadAsync(song.FilePath);
            if (stream == null)
                return NotFound();

            return File(stream, "audio/mpeg", Path.GetFileName(song.FilePath));
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var song = await _unitOfWork.Songs.GetByIdAsync(id);
            if (song == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(song.FilePath))
                await _fileStorage.DeleteAsync(song.FilePath);

            await _unitOfWork.Songs.DeleteAsync(song);
            await _unitOfWork.SaveAsync();


            return RedirectToAction(nameof(Index));
        }
    }
}
