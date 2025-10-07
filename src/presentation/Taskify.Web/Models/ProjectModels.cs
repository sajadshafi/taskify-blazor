namespace Taskify.Web.Models;

public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    string Key,
    string Status,
    DateTime StartDate,
    DateTime? EndDate,
    Guid OwnerId,
    string OwnerName,
    int MembersCount,
    int TasksCount,
    int AttachmentsCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record ProjectSummaryDto(
    Guid Id,
    string Name,
    string Description,
    string Key,
    string Status,
    DateTime StartDate,
    DateTime? EndDate,
    int MembersCount,
    int TasksCount,
    int AttachmentsCount
);

public record CreateProjectRequest(
    string Name,
    string Description,
    string Key,
    DateTime StartDate,
    DateTime? EndDate
);

public record UpdateProjectRequest(
    string Name,
    string Description,
    DateTime? EndDate
);

public record GetProjectsRequest(
    string SearchText = "",
    int PageNumber = 1,
    int PageSize = 10,
    string? Status = null,
    string? SortByColumn = null,
    string? SortDirection = null,
    DateTime? StartDateFrom = null,
    DateTime? StartDateTo = null,
    DateTime? EndDateFrom = null,
    DateTime? EndDateTo = null
);