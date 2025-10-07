using Microsoft.EntityFrameworkCore;
using Taskify.Application.Common.Interfaces;
using Taskify.Domain.Entities;
using Taskify.Infrastructure.Data;
using Taskify.SharedKernel.Common;

namespace Taskify.Infrastructure.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Project>> GetProjectsAsync(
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
        CancellationToken cancellationToken = default)
    {
        var query = _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Members)
            .Include(p => p.Tasks)
            .Include(p => p.Documents)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(p => p.Name.Contains(searchText) || 
                               p.Description.Contains(searchText) ||
                               p.Key.Contains(searchText));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (ownerId.HasValue)
        {
            query = query.Where(p => p.OwnerId == ownerId.Value);
        }

        if (startDateFrom.HasValue)
        {
            query = query.Where(p => p.StartDate >= startDateFrom.Value);
        }

        if (startDateTo.HasValue)
        {
            query = query.Where(p => p.StartDate <= startDateTo.Value);
        }

        if (endDateFrom.HasValue)
        {
            query = query.Where(p => p.EndDate >= endDateFrom.Value);
        }

        if (endDateTo.HasValue)
        {
            query = query.Where(p => p.EndDate <= endDateTo.Value);
        }

        // Apply sorting
        if (!string.IsNullOrWhiteSpace(sortByColumn))
        {
            query = sortByColumn.ToLower() switch
            {
                "name" => sortDirection == SortDirection.Ascending 
                    ? query.OrderBy(p => p.Name) 
                    : query.OrderByDescending(p => p.Name),
                "status" => sortDirection == SortDirection.Ascending 
                    ? query.OrderBy(p => p.Status) 
                    : query.OrderByDescending(p => p.Status),
                "startdate" => sortDirection == SortDirection.Ascending 
                    ? query.OrderBy(p => p.StartDate) 
                    : query.OrderByDescending(p => p.StartDate),
                "enddate" => sortDirection == SortDirection.Ascending 
                    ? query.OrderBy(p => p.EndDate) 
                    : query.OrderByDescending(p => p.EndDate),
                "createdat" => sortDirection == SortDirection.Ascending 
                    ? query.OrderBy(p => p.CreatedAt) 
                    : query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        
        var projects = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Project>(projects, totalCount, pageNumber, pageSize);
    }

    public async Task<Project?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p => p.Key == key.ToUpperInvariant(), cancellationToken);
    }

    public async Task<bool> IsKeyTakenAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .AnyAsync(p => p.Key == key.ToUpperInvariant(), cancellationToken);
    }

    public async Task<Project?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Members)
            .ThenInclude(m => m.User)
            .Include(p => p.Tasks)
            .Include(p => p.Documents)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}