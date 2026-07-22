using Microsoft.EntityFrameworkCore;
using StudentManagement.Infrastructure.Persistence.Context;

namespace StudentManagement.API.Extensions;

public static class DatabaseExtension
{
    public static void ConfigureDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(opt =>
        {
            opt.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure();
                    sqlOptions.MigrationsAssembly("StudentManagement.Infrastructure");
                }
                );
        });
    }
}
