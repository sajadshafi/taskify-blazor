namespace Taskify.Application.Features.Projects.DTOs;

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

public record CreateProjectDto(
    string Name,
    string Description,
    string Key,
    DateTime StartDate,
    DateTime? EndDate
);

public record UpdateProjectDto(
    string Name,
    string Description,
    DateTime? EndDate
);