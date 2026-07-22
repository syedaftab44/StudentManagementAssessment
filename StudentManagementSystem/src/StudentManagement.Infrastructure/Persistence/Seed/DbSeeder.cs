using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Enums;
using StudentManagement.Infrastructure.Persistence.Context;
namespace StudentManagement.Infrastructure.Persistence.Seed;
public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (await context.Users.AnyAsync(u => u.Username == "admin", cancellationToken))
        {
            logger.LogInformation("Seed: default admin user already exists, skipping.");
            return;
        }

        var adminUser = new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            IsActive = true
        };

        await context.Users.AddAsync(adminUser, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seed: default admin user created successfully.");
    }
}
