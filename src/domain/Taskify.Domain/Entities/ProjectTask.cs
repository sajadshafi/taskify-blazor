using System.ComponentModel.DataAnnotations.Schema;
using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class ProjectTask : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskType Type { get; private set; }
    public TaskStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }
    public string TaskNumber { get; private set; } = string.Empty; // e.g., "PROJ-123"
    public Guid ProjectId { get; private set; }
    public Guid? AssigneeId { get; private set; }
    public Guid ReporterId { get; private set; }
    public Guid? SprintId { get; private set; }
    public int StoryPoints { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? CompletedDate { get; private set; }

    // Navigation properties
    [ForeignKey(nameof(ProjectId))]
    public Project Project { get; private set; } = null!;
    public User? Assignee { get; private set; }
    public User Reporter { get; private set; } = null!;
    public Sprint? Sprint { get; private set; }
    public ICollection<TaskComment> Comments { get; private set; } = new List<TaskComment>();
    public ICollection<TaskAttachment> Attachments { get; private set; } = new List<TaskAttachment>();

    private ProjectTask() { }

    public ProjectTask(
        Guid id,
        string title,
        string description,
        TaskType type,
        Guid projectId,
        Guid reporterId,
        string taskNumber,
        TaskPriority priority = TaskPriority.Medium,
        int storyPoints = 0) : base(id)
    {
        Title = title;
        Description = description;
        Type = type;
        ProjectId = projectId;
        ReporterId = reporterId;
        TaskNumber = taskNumber;
        Priority = priority;
        StoryPoints = storyPoints;
        Status = TaskStatus.Open;
    }

    public void UpdateDetails(string title, string description, TaskPriority priority, int storyPoints)
    {
        Title = title;
        Description = description;
        Priority = priority;
        StoryPoints = storyPoints;
    }

    public void AssignTo(Guid? assigneeId)
    {
        AssigneeId = assigneeId;
        if (Status == TaskStatus.Open && assigneeId.HasValue)
        {
            Status = TaskStatus.InProgress;
        }
    }

    public void ChangeStatus(TaskStatus newStatus)
    {
        Status = newStatus;
        if (newStatus == TaskStatus.Done)
        {
            CompletedDate = DateTime.UtcNow;
        }
        else if (CompletedDate.HasValue)
        {
            CompletedDate = null;
        }
    }

    public void SetSprint(Guid? sprintId)
    {
        SprintId = sprintId;
    }

    public void SetDueDate(DateTime? dueDate)
    {
        DueDate = dueDate;
    }

    public void AddComment(Guid authorId, string content)
    {
        var comment = new TaskComment(Guid.NewGuid(), Id, authorId, content);
        Comments.Add(comment);
    }

    public void AddAttachment(string fileName, string filePath, Guid uploadedById)
    {
        var attachment = new TaskAttachment(Guid.NewGuid(), Id, fileName, filePath, uploadedById);
        Attachments.Add(attachment);
    }
}
