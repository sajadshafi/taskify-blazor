using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data.EntityConfigurations;

public class SprintConfiguration : IEntityTypeConfiguration<Sprint>
{
  public void Configure(EntityTypeBuilder<Sprint> builder)
  {
    builder.ToTable("sprints");

    builder.HasKey(e => e.Id);

    builder.Property(e => e.Name)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(e => e.Status)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.CreatedAt)
        .IsRequired();

    builder.Property(e => e.UpdatedAt);

    builder.Property(e => e.CreatedBy);

    builder.Property(e => e.UpdatedBy);

    // Relationships - Note: Navigation property might not exist in Sprint entity
    builder.HasOne<Project>()
        .WithMany()
        .HasForeignKey(e => e.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);

    // Indexes for better query performance
    builder.HasIndex(e => e.ProjectId);
    builder.HasIndex(e => e.Status);
    builder.HasIndex(e => e.StartDate);
    builder.HasIndex(e => e.EndDate);
    builder.HasIndex(e => e.CreatedAt);
  }
}
