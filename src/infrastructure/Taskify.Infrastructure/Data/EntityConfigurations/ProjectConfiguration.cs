using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data.EntityConfigurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
  public void Configure(EntityTypeBuilder<Project> builder)
  {
    builder.ToTable("projects");

    builder.HasKey(e => e.Id);

    builder.Property(e => e.Name)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(e => e.Description)
        .HasMaxLength(2000);

    builder.Property(e => e.Status)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.CreatedAt)
        .IsRequired();

    builder.Property(e => e.UpdatedAt);

    builder.Property(e => e.CreatedBy);

    builder.Property(e => e.UpdatedBy);

    // Index for better query performance
    builder.HasIndex(e => e.Name);
    builder.HasIndex(e => e.Status);
    builder.HasIndex(e => e.CreatedAt);
  }
}
