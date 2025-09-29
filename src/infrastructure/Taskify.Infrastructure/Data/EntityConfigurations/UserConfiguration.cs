using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.ToTable("users");

    builder.Property(e => e.FirstName)
        .IsRequired()
        .HasMaxLength(100);

    builder.Property(e => e.LastName)
        .IsRequired()
        .HasMaxLength(100);

    builder.Property(e => e.Role)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.CreatedAt)
        .IsRequired();

    builder.Property(e => e.UpdatedAt);

    builder.Property(e => e.CreatedBy);

    builder.Property(e => e.UpdatedBy);

    builder.Property(e => e.IsActive)
        .HasDefaultValue(true);

    // Index for better query performance
    builder.HasIndex(e => e.Email)
        .IsUnique();

    builder.HasIndex(e => e.UserName)
        .IsUnique();

    builder.HasIndex(e => e.Role);
  }
}
