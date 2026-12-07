using Microsoft.EntityFrameworkCore;
using Ulak.DataAccess.Contexts;
using Ulak.Entity.Common;

namespace Ulak.DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _set;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _set = _context.Set<T>();
        }


        public async Task AddAsync(T entity, CancellationToken cancellationToken = default) => await _set.AddAsync(entity, cancellationToken);

        public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => _set.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public void Remove(T entity) => _set.Remove(entity);

        public void Update(T entity) => _set.Update(entity);
    }
}
