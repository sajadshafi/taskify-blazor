using Microsoft.EntityFrameworkCore;
using Taskify.Application.Common.Interfaces;
using Taskify.Domain.Entities;
using Taskify.Infrastructure.Data;

namespace Taskify.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
  public UserRepository(ApplicationDbContext context) : base(context)
  {
  }

  public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
  {
    return await _dbSet.FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);
  }

  public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
  {
    return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
  }

  public async Task<bool> IsUserNameTakenAsync(string userName, CancellationToken cancellationToken = default)
  {
    return await _dbSet.AnyAsync(u => u.UserName == userName, cancellationToken);
  }

  public async Task<bool> IsEmailTakenAsync(string email, CancellationToken cancellationToken = default)
  {
    return await _dbSet.AnyAsync(u => u.Email == email, cancellationToken);
  }

  public async Task<IEnumerable<User>> GetProjectMembersAsync(Guid projectId, CancellationToken cancellationToken = default)
  {
    // For now, return empty list as we haven't implemented project members yet
    // This will be implemented when we add the many-to-many relationship between Users and Projects
    return await Task.FromResult(Enumerable.Empty<User>());
  }
}
