using MediatR;
using Taskify.Application.Features.Projects.DTOs;
using Taskify.Domain.Entities;
using Taskify.SharedKernel.Common;
using Taskify.SharedKernel.Results;

namespace Taskify.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQuery : QueryFilter, IRequest<Result<PagedResult<ProjectSummaryDto>>>
{
    public ProjectStatus? Status { get; set; }
    public Guid? OwnerId { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public DateTime? EndDateFrom { get; set; }
    public DateTime? EndDateTo { get; set; }
}