using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class Document : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string FilePath { get; private set; } = string.Empty;
    public long FileSize { get; private set; }
    public string ContentType { get; private set; } = string.Empty;
    public Guid ProjectId { get; private set; }
    public Guid UploadedById { get; private set; }
    public DocumentType Type { get; private set; }
    public DateTime UploadedDate { get; private set; }

    // Navigation properties
    public Project Project { get; private set; } = null!;
    public User UploadedBy { get; private set; } = null!;

    private Document() { }

    public Document(
        Guid id,
        string name,
        string description,
        string filePath,
        Guid projectId,
        Guid uploadedById,
        DocumentType type,
        long fileSize = 0,
        string contentType = "") : base(id)
    {
        Name = name;
        Description = description;
        FilePath = filePath;
        ProjectId = projectId;
        UploadedById = uploadedById;
        Type = type;
        FileSize = fileSize;
        ContentType = contentType;
        UploadedDate = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string description, DocumentType type)
    {
        Name = name;
        Description = description;
        Type = type;
    }
}

public enum DocumentType
{
    Specification = 0,
    Design = 1,
    Manual = 2,
    Report = 3,
    Other = 4
}
