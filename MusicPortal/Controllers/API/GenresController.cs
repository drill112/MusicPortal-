using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicPortal.DAL.Entities;
using MusicPortal.Repositories;

namespace MusicPortal.Controllers.Api
{
    [ApiController]
    [Route("api/genres")]
    [Authorize(Roles = "Admin")]
    public class GenresController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public GenresController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var genre = await _unitOfWork.Genres.GetByIdAsync(id);
            if (genre == null)
                return NotFound();

            return Ok(genre);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Genre genre)
        {
            await _unitOfWork.Genres.AddAsync(genre);
            await _unitOfWork.SaveAsync();
            return Ok(genre);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Genre genre)
        {
            if (id != genre.Id)
                return BadRequest();

            await _unitOfWork.Genres.UpdateAsync(genre);
            await _unitOfWork.SaveAsync();
            return Ok(genre);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var genre = await _unitOfWork.Genres.GetByIdAsync(id);
            if (genre == null)
                return NotFound();

            await _unitOfWork.Genres.DeleteAsync(genre);
            await _unitOfWork.SaveAsync();
            return NoContent();
        }
    }
}

