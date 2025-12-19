using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicPortal.DAL.Entities;
using MusicPortal.Repositories;

namespace MusicPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Genres()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();
            return View(genres);
        }

        [HttpGet]
        public IActionResult CreateGenre()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGenre(Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            await _unitOfWork.Genres.AddAsync(genre);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Genres));
        }

        [HttpGet]
        public async Task<IActionResult> EditGenre(int id)
        {
            var genre = await _unitOfWork.Genres.GetByIdAsync(id);
            if (genre == null)
                return NotFound();

            return View(genre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGenre(Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            await _unitOfWork.Genres.UpdateAsync(genre);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Genres));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var genre = await _unitOfWork.Genres.GetByIdAsync(id);
            if (genre == null)
                return NotFound();

            await _unitOfWork.Genres.DeleteAsync(genre);
            await _unitOfWork.SaveAsync();

            return RedirectToAction(nameof(Genres));
        }
    }
}
