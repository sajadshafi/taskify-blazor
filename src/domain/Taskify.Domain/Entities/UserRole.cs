using Microsoft.AspNetCore.Identity;

namespace Taskify.Domain.Entities;

public enum UserRoleType
{
    SuperAdmin = 0,
    Admin = 1,
    TeamLead = 2,
    Member = 3
}

public class UserRole : IdentityRole<Guid>
{
    public string Description { get; private set; } = string.Empty;
    public UserRoleType RoleType { get; private set; }

    // Audit fields
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }

    private UserRole()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public UserRole(string name, string description, UserRoleType roleType, Guid? createdBy = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        NormalizedName = name.ToUpperInvariant();
        Description = description;
        RoleType = roleType;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void UpdateDescription(string description, Guid? updatedBy = null)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
