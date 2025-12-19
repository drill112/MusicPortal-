using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MusicPortal.DAL.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название жанра")]
        [Display(Name = "Название жанра")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Song>? Songs { get; set; }
    }
}

