using Taskify.Web.Models;

namespace Taskify.Web.Services;

public interface IProjectsApiService
{
    Task<Result<ProjectSummaryDto>?> GetProjectsAsync(GetProjectsRequest request);
    Task<Result<ProjectDto>?> GetProjectAsync(Guid id);
    Task<Result<ProjectDto>?> CreateProjectAsync(CreateProjectRequest request);
    Task<Result<ProjectDto>?> UpdateProjectAsync(Guid id, UpdateProjectRequest request);
    Task<Result?> DeleteProjectAsync(Guid id);
}