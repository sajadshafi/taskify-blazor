using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data.EntityConfigurations;

public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
{
  public void Configure(EntityTypeBuilder<ProjectTask> builder)
  {
    builder.ToTable("project_tasks");

    builder.HasKey(e => e.Id);

    builder.Property(e => e.Title)
        .IsRequired()
        .HasMaxLength(300);

    builder.Property(e => e.Description)
        .HasMaxLength(2000);

    builder.Property(e => e.Status)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.Priority)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.Type)
        .HasConversion<string>()
        .IsRequired();

    builder.Property(e => e.TaskNumber)
        .IsRequired()
        .HasMaxLength(50);

    builder.Property(e => e.StoryPoints)
        .HasDefaultValue(0);

    builder.Property(e => e.DueDate);

    builder.Property(e => e.CompletedDate);

    builder.Property(e => e.CreatedAt)
        .IsRequired();

    builder.Property(e => e.UpdatedAt);

    builder.Property(e => e.CreatedBy);

    builder.Property(e => e.UpdatedBy);

    // Relationships
    builder.HasOne(pt => pt.Project)
        .WithMany()
        .HasForeignKey(e => e.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne(pt => pt.Assignee)
        .WithMany()
        .HasForeignKey(e => e.AssigneeId)
        .OnDelete(DeleteBehavior.SetNull);

    builder.HasOne(pt => pt.Reporter)
        .WithMany()
        .HasForeignKey(e => e.ReporterId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne(pt => pt.Sprint)
        .WithMany()
        .HasForeignKey(e => e.SprintId)
        .OnDelete(DeleteBehavior.SetNull);

    // Indexes for better query performance
    builder.HasIndex(e => e.ProjectId);
    builder.HasIndex(e => e.AssigneeId);
    builder.HasIndex(e => e.ReporterId);
    builder.HasIndex(e => e.SprintId);
    builder.HasIndex(e => e.Status);
    builder.HasIndex(e => e.Priority);
    builder.HasIndex(e => e.Type);
    builder.HasIndex(e => e.CreatedAt);
  }
}
