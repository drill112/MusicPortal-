using MusicPortal.Data;
using MusicPortal.DAL.Entities;

namespace MusicPortal.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public IRepository<Song> Songs { get; }
        public IRepository<Genre> Genres { get; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Songs = new Repository<Song>(_db);
            Genres = new Repository<Genre>(_db);
        }

        public Task SaveAsync()
        {
            return _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}

