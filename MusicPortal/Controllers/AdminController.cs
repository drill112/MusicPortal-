using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MusicPortal.DAL.Entities;
using MusicPortal.Models;
using MusicPortal.Repositories;

namespace MusicPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public IActionResult Users()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            user.IsApproved = true;
            await _userManager.UpdateAsync(user);

            TempData["Message"] = "Пользователь подтверждён";
            return RedirectToAction(nameof(Users));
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
        public IActionResult Spa()
        {
            return View();
        }
    }
}
