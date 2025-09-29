using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Taskify.Domain.Entities;

namespace Taskify.Infrastructure.Data;

public static class DataSeeder
{
  public static async Task SeedAsync(IServiceProvider serviceProvider)
  {
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<UserRole>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

    try
    {
      // Ensure database is created
      await context.Database.EnsureCreatedAsync();

      // Seed Roles
      await SeedRolesAsync(roleManager, logger);

      // Seed SuperAdmin User
      await SeedSuperAdminAsync(userManager, logger);

      await context.SaveChangesAsync();
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "An error occurred while seeding the database");
      throw;
    }
  }

  private static async Task SeedRolesAsync(RoleManager<UserRole> roleManager, ILogger logger)
  {
    var roles = new[]
    {
            new UserRole("SuperAdmin", "System super administrator with full access", UserRoleType.SuperAdmin),
            new UserRole("Admin", "Administrator with project management access", UserRoleType.Admin),
            new UserRole("TeamLead", "Team lead with task assignment access", UserRoleType.TeamLead),
            new UserRole("Member", "Team member with task execution access", UserRoleType.Member)
        };

    foreach (var role in roles)
    {
      if (!await roleManager.RoleExistsAsync(role.Name!))
      {
        var result = await roleManager.CreateAsync(role);
        if (result.Succeeded)
        {
          logger.LogInformation("Created role: {RoleName}", role.Name);
        }
        else
        {
          logger.LogError("Failed to create role: {RoleName}. Errors: {Errors}",
              role.Name, string.Join(", ", result.Errors.Select(e => e.Description)));
        }
      }
    }
  }

  private static async Task SeedSuperAdminAsync(UserManager<User> userManager, ILogger logger)
  {
    const string superAdminEmail = "superadmin@taskify.com";
    const string superAdminUserName = "superadmin";
    const string superAdminPassword = "SuperAdmin@123";

    var existingUser = await userManager.FindByEmailAsync(superAdminEmail);
    if (existingUser == null)
    {
      var superAdmin = new User(
          superAdminUserName,
          superAdminEmail,
          "Super",
          "Admin",
          UserRoleType.SuperAdmin,
          "+1234567890");

      var result = await userManager.CreateAsync(superAdmin, superAdminPassword);
      if (result.Succeeded)
      {
        logger.LogInformation("Created SuperAdmin user: {Email}", superAdminEmail);

        // Assign SuperAdmin role
        await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
        logger.LogInformation("Assigned SuperAdmin role to user: {Email}", superAdminEmail);
      }
      else
      {
        logger.LogError("Failed to create SuperAdmin user: {Email}. Errors: {Errors}",
            superAdminEmail, string.Join(", ", result.Errors.Select(e => e.Description)));
      }
    }
    else
    {
      logger.LogInformation("SuperAdmin user already exists: {Email}", superAdminEmail);
    }
  }
}
