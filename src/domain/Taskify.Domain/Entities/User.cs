using Microsoft.AspNetCore.Identity;
using Taskify.SharedKernel.Domain;

namespace Taskify.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public UserRoleType Role { get; private set; }

    // Audit fields
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }

    private User()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public User(
        string userName,
        string email,
        string firstName,
        string lastName,
        UserRoleType role,
        string? phoneNumber = null,
        Guid? createdBy = null)
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        PhoneNumber = phoneNumber;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void UpdateProfile(string firstName, string lastName, string? phoneNumber, Guid? updatedBy = null)
    {
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    public void ChangeRole(UserRoleType newRole, Guid? updatedBy = null)
    {
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    public void Activate(Guid? updatedBy = null)
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    public void Deactivate(Guid? updatedBy = null)
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }

    public string FullName => $"{FirstName} {LastName}";
}
