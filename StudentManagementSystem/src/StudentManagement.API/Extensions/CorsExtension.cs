using Microsoft.Extensions.DependencyInjection;

namespace StudentManagement.API.Extensions;

/// <summary>
/// Extension methods for configuring CORS policy.
/// </summary>
public static class CorsExtension
{
    public static void ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });
    }

    public static void UseDefaultCors(this WebApplication app)
    {
        app.UseCors();
    }
}
