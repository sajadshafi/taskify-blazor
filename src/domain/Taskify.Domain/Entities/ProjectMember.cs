using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class ProjectMember : Entity
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public ProjectMemberRole Role { get; private set; }
    public DateTime JoinedDate { get; private set; }

    // Navigation properties
    public Project Project { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private ProjectMember() { }

    public ProjectMember(
        Guid id,
        Guid projectId,
        Guid userId,
        ProjectMemberRole role) : base(id)
    {
        ProjectId = projectId;
        UserId = userId;
        Role = role;
        JoinedDate = DateTime.UtcNow;
    }

    public void UpdateRole(ProjectMemberRole newRole)
    {
        Role = newRole;
    }
}
