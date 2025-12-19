using MusicPortal.DAL.Entities;

namespace MusicPortal.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Song> Songs { get; }
        IRepository<Genre> Genres { get; }

        Task SaveAsync();
    }
}
