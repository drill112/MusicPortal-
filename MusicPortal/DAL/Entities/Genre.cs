using System.ComponentModel.DataAnnotations;

namespace MusicPortal.DAL.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}


