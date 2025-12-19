using MusicPortal.Models;
using System.ComponentModel.DataAnnotations;

namespace MusicPortal.DAL.Entities
{
    public class Song
    {
        public int Id { get; set; }

        [Required(
            ErrorMessageResourceName = "Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Display(Name = "Title", ResourceType = typeof(SharedResource))]
        public string Title { get; set; } = string.Empty;

        [Required(
            ErrorMessageResourceName = "Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Display(Name = "Genre", ResourceType = typeof(SharedResource))]
        public int GenreId { get; set; }

        public Genre? Genre { get; set; }

        [Display(Name = "UploadedBy", ResourceType = typeof(SharedResource))]
        public string? UploadedById { get; set; }

        public ApplicationUser? UploadedBy { get; set; }

        [Display(Name = "UploadDate", ResourceType = typeof(SharedResource))]
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Display(Name = "FilePath", ResourceType = typeof(SharedResource))]
        public string FilePath { get; set; } = string.Empty;
    }
}
