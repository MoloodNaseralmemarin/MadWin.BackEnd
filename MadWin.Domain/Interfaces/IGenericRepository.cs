using MadWin.Domain.Entities.Common;
using System.Linq.Expressions;

namespace MadWin.Domain.Interfaces
{
    /// <summary>
    /// Base of every repository: Guid keys only.
    /// </summary>
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task AddAsync(T entity);

        Task<T> GetByIdAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        void Remove(T entity);

        void Update(T entity);

        Task SaveChangesAsync();

        IQueryable<T> GetQuery();

        Task<List<T>> GetByIdsAsync(IEnumerable<Guid> ids);

        Task<List<T>> GetByConditionAsync(Expression<Func<T, bool>> predicate);

        void UpdateRange(IEnumerable<T> entities);
    }
}
