using GymManagement.DAL.DataSeading;
using GymManagement.DAL.DBContext;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Project_MVC__GYM_
{
    public static class ProgramExtention
    {
        public static async Task MigrateAndSeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDBContext>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
                if (pending.Any())
                {
                    logger.LogInformation("Applying {Count} pending migrations", pending.Count);
                    await dbContext.Database.MigrateAsync();
                }

                var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
                await GymDataSeeding.SeedAsync(dbContext, seedPath);
                await IdentityDataSeading.SeedIdentityDataAsync(roleManager, userManager);

                logger.LogInformation("Database migration and seeding completed");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database migration or seeding failed");
                throw;
            }
        }
    }
}