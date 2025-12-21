namespace MusicPortal.ViewModels.DTO
{
    public class SongDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
        public DateTime UploadDate { get; set; }
    }
}

