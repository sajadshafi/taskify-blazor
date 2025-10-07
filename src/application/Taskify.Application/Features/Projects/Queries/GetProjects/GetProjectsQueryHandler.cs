using MediatR;
using Microsoft.Extensions.Logging;
using Taskify.Application.Common.Interfaces;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.SharedKernel.Common;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, Result<PagedResult<ProjectSummaryDto>>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<GetProjectsQueryHandler> _logger;

    public GetProjectsQueryHandler(IProjectRepository projectRepository, ILogger<GetProjectsQueryHandler> logger)
    {
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task<Result<PagedResult<ProjectSummaryDto>>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Getting projects with filters: SearchText={SearchText}, Status={Status}, PageNumber={PageNumber}, PageSize={PageSize}",
                request.SearchText, request.Status, request.PageNumber, request.PageSize);

            var result = await _projectRepository.GetProjectsAsync(
                searchText: request.SearchText,
                status: request.Status,
                ownerId: request.OwnerId,
                startDateFrom: request.StartDateFrom,
                startDateTo: request.StartDateTo,
                endDateFrom: request.EndDateFrom,
                endDateTo: request.EndDateTo,
                sortByColumn: request.SortFilter?.SortByColumn,
                sortDirection: request.SortFilter?.SortDirection ?? SortDirection.Ascending,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                cancellationToken: cancellationToken);

            var projectSummaries = result.Items.Select(p => new ProjectSummaryDto(
                p.Id,
                p.Name,
                p.Description,
                p.Key,
                p.Status.ToString(),
                p.StartDate,
                p.EndDate,
                p.Members.Count,
                p.Tasks.Count,
                p.Documents.Count
            )).ToList();

            var pagedResult = new PagedResult<ProjectSummaryDto>(
                projectSummaries,
                result.TotalCount,
                result.PageNumber,
                result.PageSize);

            _logger.LogInformation("Successfully retrieved {Count} projects out of {Total} total projects", 
                projectSummaries.Count, result.TotalCount);

            return Result.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting projects");
            return Result.Failure<PagedResult<ProjectSummaryDto>>([Error.ServerError("Projects.GetError", "An error occurred while retrieving projects")]);
        }
    }
}