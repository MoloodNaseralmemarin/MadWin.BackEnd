using MadWin.Domain.Entities.Common;
using MadWin.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MadWin.Infrastructure.Repositories
{
    /// <summary>
    /// Generic EF Core repository. Read-only helpers use no-tracking
    /// so lookups don't pollute the change tracker.
    /// </summary>
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            entity.CreateDate = DateTime.UtcNow;
            entity.LastUpdateDate = DateTime.UtcNow;
            entity.IsDelete = false;
            await _dbSet.AddAsync(entity);
        }

        public async Task<T> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public void Remove(T entity) => _dbSet.Remove(entity);

        public void Update(T entity)
        {
            entity.LastUpdateDate = DateTime.UtcNow;
            _dbSet.Update(entity);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public IQueryable<T> GetQuery() => _dbSet.AsQueryable();

        public async Task<List<T>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            return await _dbSet
                .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                .ToListAsync();
        }

        public async Task<List<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .AsNoTracking()
                .ToListAsync();
        }

        public void UpdateRange(IEnumerable<T> entities) => _dbSet.UpdateRange(entities);
    }
}
