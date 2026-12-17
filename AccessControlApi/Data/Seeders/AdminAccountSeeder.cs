using AccessControlApi.Entities;
using AccessControlApi.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Data.Seeders;

public static class AdminAccountSeeder
{
    public static async Task SeedInitialSuperAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AccessControlDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("AdminAccountSeeder");

        try
        {
            if (!await db.AdminAccounts.AnyAsync())
            {
                var defaultAdmin = new AdminAccount
                {
                    Username = "admin",
                    Fullname = "Administrator Systemu",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = AdminRole.SuperAdmin,
                    MustChangePassword = true,
                    CreatedAt = DateTime.UtcNow
                };

                db.AdminAccounts.Add(defaultAdmin);
                await db.SaveChangesAsync();

                logger.LogWarning("Utworzono domyślne konto administratora (login: admin, hasło: Admin123!). Zmień hasło po pierwszym zalogowaniu.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Błąd podczas sprawdzania/inicjalizacji konta administratora.");
        }
    }
}
