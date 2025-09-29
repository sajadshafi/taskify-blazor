using Taskify.Domain.Entities;
using Taskify.SharedKernel.Repositories;

namespace Taskify.Application.Common.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
  Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
  Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
  Task<bool> IsUserNameTakenAsync(string userName, CancellationToken cancellationToken = default);
  Task<bool> IsEmailTakenAsync(string email, CancellationToken cancellationToken = default);
  Task<IEnumerable<User>> GetProjectMembersAsync(Guid projectId, CancellationToken cancellationToken = default);
}