using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class Sprint : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid ProjectId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public SprintStatus Status { get; private set; }
    public int Capacity { get; private set; } // Total story points capacity

    // Navigation properties
    public Project Project { get; private set; } = null!;
    public ICollection<ProjectTask> Tasks { get; private set; } = new List<ProjectTask>();

    private Sprint() { }

    public Sprint(
        Guid id,
        string name,
        string description,
        Guid projectId,
        DateTime startDate,
        DateTime endDate,
        int capacity = 0) : base(id)
    {
        Name = name;
        Description = description;
        ProjectId = projectId;
        StartDate = startDate;
        EndDate = endDate;
        Capacity = capacity;
        Status = SprintStatus.Planning;
    }

    public void UpdateDetails(string name, string description, DateTime startDate, DateTime endDate, int capacity)
    {
        Name = name;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        Capacity = capacity;
    }

    public void Start()
    {
        Status = SprintStatus.Active;
    }

    public void Complete()
    {
        Status = SprintStatus.Completed;
    }

    public void Cancel()
    {
        Status = SprintStatus.Cancelled;
    }

    public int GetTotalStoryPoints()
    {
        return Tasks.Sum(t => t.StoryPoints);
    }

    public int GetCompletedStoryPoints()
    {
        return Tasks.Where(t => t.Status == TaskStatus.Done).Sum(t => t.StoryPoints);
    }
}

public enum SprintStatus
{
    Planning = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3
}
