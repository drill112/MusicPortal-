using System.ComponentModel.DataAnnotations;

namespace MusicPortal.ViewModels
{
    public class SongUploadViewModel
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int GenreId { get; set; }

        [Required]
        public IFormFile File { get; set; } = default!;
    }
}

