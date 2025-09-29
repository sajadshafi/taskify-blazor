namespace Taskify.SharedKernel.Domain;

public abstract class Entity
{
  public Guid Id { get; protected set; }
  public DateTime CreatedAt { get; protected set; }
  public DateTime? UpdatedAt { get; protected set; }
  public string? CreatedBy { get; protected set; }
  public string? UpdatedBy { get; protected set; }

  protected Entity(Guid id)
  {
    Id = id;
    CreatedAt = DateTime.UtcNow;
  }

  protected Entity() { }

  public override bool Equals(object? obj)
  {
    return obj is Entity entity && Id.Equals(entity.Id);
  }

  public override int GetHashCode()
  {
    return Id.GetHashCode();
  }
}
