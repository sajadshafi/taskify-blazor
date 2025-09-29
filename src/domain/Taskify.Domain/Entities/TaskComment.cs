using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class TaskComment : Entity
{
    public Guid TaskId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime CommentDate { get; private set; }

    // Navigation properties
    public ProjectTask Task { get; private set; } = null!;
    public User Author { get; private set; } = null!;

    private TaskComment() { }

    public TaskComment(
        Guid id,
        Guid taskId,
        Guid authorId,
        string content) : base(id)
    {
        TaskId = taskId;
        AuthorId = authorId;
        Content = content;
        CommentDate = DateTime.UtcNow;
    }

    public void UpdateContent(string newContent)
    {
        Content = newContent;
    }
}
