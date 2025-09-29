using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class TaskAttachment : Entity
{
    public Guid TaskId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public long FileSize { get; private set; }
    public string ContentType { get; private set; } = string.Empty;
    public Guid UploadedById { get; private set; }
    public DateTime UploadedDate { get; private set; }

    // Navigation properties
    public ProjectTask Task { get; private set; } = null!;
    public User UploadedBy { get; private set; } = null!;

    private TaskAttachment() { }

    public TaskAttachment(
        Guid id,
        Guid taskId,
        string fileName,
        string filePath,
        Guid uploadedById,
        long fileSize = 0,
        string contentType = "") : base(id)
    {
        TaskId = taskId;
        FileName = fileName;
        FilePath = filePath;
        UploadedById = uploadedById;
        FileSize = fileSize;
        ContentType = contentType;
        UploadedDate = DateTime.UtcNow;
    }
}
