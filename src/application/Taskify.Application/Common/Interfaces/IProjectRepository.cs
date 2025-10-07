using Taskify.Domain.Entities;
using Taskify.SharedKernel.Common;
using Taskify.SharedKernel.Repositories;

namespace Taskify.Application.Common.Interfaces;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<PagedResult<Project>> GetProjectsAsync(
        string? searchText = null,
        ProjectStatus? status = null,
        Guid? ownerId = null,
        DateTime? startDateFrom = null,
        DateTime? startDateTo = null,
        DateTime? endDateFrom = null,
        DateTime? endDateTo = null,
        string? sortByColumn = null,
        SortDirection sortDirection = SortDirection.Ascending,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<Project?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
    Task<bool> IsKeyTakenAsync(string key, CancellationToken cancellationToken = default);
    Task<Project?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}