using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class Project : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Key { get; private set; } = string.Empty; // Unique project key like "PROJ", "TSK"
    public ProjectStatus Status { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public Guid OwnerId { get; private set; }
    
    // Navigation properties
    public User Owner { get; private set; } = null!;
    public ICollection<ProjectMember> Members { get; private set; } = new List<ProjectMember>();
    public ICollection<ProjectTask> Tasks { get; private set; } = new List<ProjectTask>();
    public ICollection<Document> Documents { get; private set; } = new List<Document>();

    private Project() { }

    public Project(
        Guid id,
        string name,
        string description,
        string key,
        Guid ownerId,
        DateTime startDate,
        DateTime? endDate = null) : base(id)
    {
        Name = name;
        Description = description;
        Key = key.ToUpperInvariant();
        OwnerId = ownerId;
        StartDate = startDate;
        EndDate = endDate;
        Status = ProjectStatus.Planning;
    }

    public void UpdateDetails(string name, string description, DateTime? endDate)
    {
        Name = name;
        Description = description;
        EndDate = endDate;
    }

    public void ChangeStatus(ProjectStatus newStatus)
    {
        Status = newStatus;
    }

    public void AddMember(Guid userId, ProjectMemberRole role)
    {
        var existingMember = Members.FirstOrDefault(m => m.UserId == userId);
        if (existingMember == null)
        {
            var member = new ProjectMember(Guid.NewGuid(), Id, userId, role);
            Members.Add(member);
        }
    }

    public void RemoveMember(Guid userId)
    {
        var member = Members.FirstOrDefault(m => m.UserId == userId);
        if (member != null)
        {
            Members.Remove(member);
        }
    }

    public void UpdateMemberRole(Guid userId, ProjectMemberRole newRole)
    {
        var member = Members.FirstOrDefault(m => m.UserId == userId);
        if (member != null)
        {
            member.UpdateRole(newRole);
        }
    }
}
