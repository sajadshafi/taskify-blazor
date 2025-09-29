using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Taskify.Infrastructure.Data;
using Taskify.SharedKernel.Repositories;

namespace Taskify.Infrastructure.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
  protected readonly ApplicationDbContext _context;
  protected readonly DbSet<TEntity> _dbSet;

  public GenericRepository(ApplicationDbContext context)
  {
    _context = context;
    _dbSet = context.Set<TEntity>();
  }

  public async Task<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
  {
    return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
  }

  public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
  {
    return await _dbSet.ToListAsync(cancellationToken);
  }

  public async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
  {
    return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
  }

  public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
  {
    return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
  }

  public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
  {
    return await _dbSet.AnyAsync(predicate, cancellationToken);
  }

  public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
  {
    if (predicate == null)
      return await _dbSet.CountAsync(cancellationToken);

    return await _dbSet.CountAsync(predicate, cancellationToken);
  }

  public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
  {
    await _dbSet.AddAsync(entity, cancellationToken);
    return entity;
  }

  public async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
  {
    await _dbSet.AddRangeAsync(entities, cancellationToken);
    return entities;
  }

  public void Update(TEntity entity)
  {
    _dbSet.Update(entity);
  }

  public void UpdateRange(IEnumerable<TEntity> entities)
  {
    _dbSet.UpdateRange(entities);
  }

  public void Remove(TEntity entity)
  {
    _dbSet.Remove(entity);
  }

  public void RemoveRange(IEnumerable<TEntity> entities)
  {
    _dbSet.RemoveRange(entities);
  }

  public async Task RemoveByIdAsync(object id, CancellationToken cancellationToken = default)
  {
    var entity = await GetByIdAsync(id, cancellationToken);
    if (entity != null)
    {
      Remove(entity);
    }
  }
}
