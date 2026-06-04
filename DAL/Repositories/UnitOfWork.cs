using Core.Interfaces;
using DAL.Data;

namespace DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PawPawDbContext _context;
        private readonly Dictionary<string, object> _repositories = new();

        public UnitOfWork(PawPawDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            var key = typeof(T).Name;

            if (!_repositories.TryGetValue(key, out var repo))
            {
                repo = new GenericRepository<T>(_context);
                _repositories[key] = repo;
            }

            return (IGenericRepository<T>)repo;
        }

        public async Task<int> Complete_Async()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}
