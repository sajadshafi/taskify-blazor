using System.Linq.Expressions;

namespace Taskify.SharedKernel.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class
{
  Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
  Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
  Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
  Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
  Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
  Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);

  Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
  Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

  void Update(TEntity entity);
  void UpdateRange(IEnumerable<TEntity> entities);

  void Remove(TEntity entity);
  void RemoveRange(IEnumerable<TEntity> entities);
  Task RemoveByIdAsync(object id, CancellationToken cancellationToken = default);
}
