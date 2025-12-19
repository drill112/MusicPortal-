using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPortal.DAL.Entities;
using MusicPortal.Models;
using MusicPortal.Repositories;
using MusicPortal.Services;
using MusicPortal.ViewModels;

namespace MusicPortal.Controllers
{
    [Authorize]
    public class SongsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorage _storage;
        private readonly UserManager<ApplicationUser> _userManager;

        public SongsController(
            IUnitOfWork unitOfWork,
            IFileStorage storage,
            UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _storage = storage;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(
            int? genreId,
            string sort = "date_desc",
            int page = 1)
        {
            const int pageSize = 5;

            IQueryable<Song> query = _unitOfWork.Songs.Query();
            query = query.Include(s => s.Genre);

            if (genreId.HasValue)
                query = query.Where(s => s.GenreId == genreId);

            query = sort switch
            {
                "title_asc" => query.OrderBy(s => s.Title),
                "title_desc" => query.OrderByDescending(s => s.Title),
                "date_asc" => query.OrderBy(s => s.UploadDate),
                _ => query.OrderByDescending(s => s.UploadDate)
            };

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
            ViewBag.Sort = sort;
            ViewBag.GenreId = genreId;

            var model = new PagedResult<Song>
            {
                Items = items,
                PageNumber = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
            return View(new SongUploadViewModel());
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

            if (model.File.Length > 100 * 1024 * 1024)
            {
                ModelState.AddModelError("File", "Файл слишком большой (максимум 100 МБ).");
                ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
                return View(model);
            }

            var allowed = new[] { ".mp3", ".wav", ".flac", ".m4a" };
            string path;

            try
            {
                path = await _storage.SaveAsync(model.File, allowed);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("File", ex.Message);
                ViewBag.Genres = await _unitOfWork.Genres.GetAllAsync();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            var song = new Song
            {
                Title = model.Title,
                GenreId = model.GenreId,
                UploadedById = user?.Id,
                FilePath = path,
                UploadDate = DateTime.UtcNow
            };

            await _unitOfWork.Songs.AddAsync(song);
            await _unitOfWork.SaveAsync();

            TempData["Message"] = "Песня успешно загружена.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Download(int id)
        {
            var song = await _unitOfWork.Songs.GetByIdAsync(id);
            if (song == null || string.IsNullOrWhiteSpace(song.FilePath))
                return NotFound();

            var stream = await _storage.OpenReadAsync(song.FilePath);
            var fileName = $"{song.Title}{Path.GetExtension(song.FilePath)}";

            return File(stream, "application/octet-stream", fileName);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var song = await _unitOfWork.Songs.GetByIdAsync(id);
            if (song == null) return NotFound();

            return View(song);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var song = await _unitOfWork.Songs.GetByIdAsync(id);
            if (song == null) return NotFound();

            await _unitOfWork.Songs.DeleteAsync(song);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

