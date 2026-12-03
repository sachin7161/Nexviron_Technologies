
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexviron.Infrastructure.Identity;
using Nexviron.Infrastructure.Persistence.Seeder;
using Nexviron.Infrastructure.Services;

namespace Nexviron.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<NexvironDbContext>();

        // --------------------------------------------
        // Apply pending EF Core migrations
        // --------------------------------------------

        //await dbContext.Database.MigrateAsync();

        var pendingMigrations =
            (await dbContext.Database.GetPendingMigrationsAsync())
            .ToList();

        if (pendingMigrations.Count > 0)
        {
            // Pending migrations available
            await dbContext.Database.MigrateAsync();
        }
        else
        {
            // No pending migrations - skip
            // Nothing to do
        }

        // --------------------------------------------
        // Execute database SQL scripts
        // --------------------------------------------

        var databaseScriptService =
            scope.ServiceProvider
                .GetRequiredService<DatabaseScriptService>();

        await databaseScriptService.ExecuteScriptsAsync();

        // --------------------------------------------
        // Seed roles and initial Super Admin
        // --------------------------------------------

        var userManager =
            scope.ServiceProvider
                .GetRequiredService<UserManager<AppUser>>();

        var roleManager =
            scope.ServiceProvider
                .GetRequiredService<RoleManager<AppRole>>();

        await DatabaseSeeder.SeedAsync(
            dbContext,
            userManager,
            roleManager);
    }
}
