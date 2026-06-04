using Core.Interfaces;
using Core.Specifications;
using DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly PawPawDbContext _context;

        public GenericRepository(PawPawDbContext context)
        {
            _context = context;
        }

        public async Task<T?> Get_By_Id_Async(int id)
            => await _context.Set<T>().FindAsync(id);

        public async Task<IReadOnlyList<T>> Get_All_Async()
            => await _context.Set<T>().ToListAsync();

        public async Task<T?> Get_By_Id_With_Spec_Async(ISpecification<T> spec)
            => await Specification_Evaluator<T>
                .Get_Query(_context.Set<T>().AsQueryable(), spec)
                .FirstOrDefaultAsync();

        public async Task<IReadOnlyList<T>> Get_All_With_Spec_Async(ISpecification<T> spec)
            => await Specification_Evaluator<T>
                .Get_Query(_context.Set<T>().AsQueryable(), spec)
                .ToListAsync();

        public async Task<int> Count_Async(ISpecification<T> spec)
            => await Specification_Evaluator<T>
                .Get_Query(_context.Set<T>().AsQueryable(), spec)
                .CountAsync();

        public async Task Add_Async(T entity)
            => await _context.Set<T>().AddAsync(entity);

        public void Update(T entity)
            => _context.Set<T>().Update(entity);

        public void Delete(T entity)
            => _context.Set<T>().Remove(entity);
    }
}
