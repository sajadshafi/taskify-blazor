using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<User, UserRole, Guid>
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
  {
  }

  public DbSet<Project> Projects { get; set; }
  public DbSet<ProjectTask> Tasks { get; set; }
  public DbSet<Sprint> Sprints { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    if (!optionsBuilder.IsConfigured)
    {
      // Add snake_case naming convention
      optionsBuilder.UseSnakeCaseNamingConvention();
    }

    base.OnConfiguring(optionsBuilder);
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Apply all entity configurations from the current assembly
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
  }
}
