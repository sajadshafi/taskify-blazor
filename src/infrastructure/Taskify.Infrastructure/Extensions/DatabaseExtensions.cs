using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Taskify.Infrastructure.Data;

namespace Taskify.Infrastructure.Extensions;

public static class DatabaseExtensions
{
  /// <summary>
  /// Applies any pending migrations and creates the database if it doesn't exist
  /// </summary>
  /// <param name="app">The web application</param>
  /// <returns>The web application for method chaining</returns>
  public static async Task<WebApplication> MigrateAsync(this WebApplication app)
  {
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

    try
    {
      logger.LogInformation("Starting database migration...");

      // Ensure database is created and apply migrations
      await context.Database.MigrateAsync();

      logger.LogInformation("Database migration completed successfully");
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "An error occurred while migrating the database");
      throw;
    }

    return app;
  }

  /// <summary>
  /// Synchronous version of MigrateAsync with data seeding
  /// </summary>
  /// <param name="app">The web application</param>
  /// <returns>The web application for method chaining</returns>
  public static WebApplication MigrateDatabase(this WebApplication app)
  {
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

    try
    {
      logger.LogInformation("Starting database migration...");

      // Ensure database is created and apply migrations
      context.Database.Migrate();

      logger.LogInformation("Database migration completed successfully");

      // Seed initial data
      logger.LogInformation("Starting data seeding...");
      DataSeeder.SeedAsync(app.Services).GetAwaiter().GetResult();
      logger.LogInformation("Data seeding completed successfully");
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "An error occurred while migrating the database");
      throw;
    }

    return app;
  }
}
