using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data.EntityConfigurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
  public void Configure(EntityTypeBuilder<UserRole> builder)
  {
    builder.ToTable("roles");

    builder.Property(e => e.Description)
        .HasMaxLength(500);

    builder.Property(e => e.RoleType)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.CreatedAt)
        .IsRequired();

    builder.Property(e => e.UpdatedAt);

    builder.Property(e => e.CreatedBy);

    builder.Property(e => e.UpdatedBy);

    // Index for better query performance
    builder.HasIndex(e => e.RoleType)
        .IsUnique();
  }
}
