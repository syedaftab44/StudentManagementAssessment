using Microsoft.OpenApi.Models;

namespace StudentManagement.API.Extensions;

/// <summary>
/// Extension methods for configuring Swagger / OpenAPI documentation.
/// </summary>
public static class SwaggerExtension
{
    public static void ConfigureSwagger(
        this IServiceCollection services,
        IWebHostEnvironment environment)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = $"Student Management API ({environment.EnvironmentName})",
                Description = "Student Management System API",
                Contact = new OpenApiContact
                {
                    Name = "Student Management Support",
                    Email = "student@gmail.com",
                    Url = new Uri("https://www.student.in/")
                }
            });

            // JWT Authentication
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Enter JWT token.\n\nExample: Bearer {your token}",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            c.DescribeAllParametersInCamelCase();
        });
    }

    public static void AddSwagger(this IApplicationBuilder app)
    {
        app.UseSwagger();
    }

    public static void AddSwaggerUI(this IApplicationBuilder app)
    {
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Management API v1");
            c.DisplayRequestDuration();
            c.EnableDeepLinking();
            c.DocumentTitle = "Student Management API";
        });
    }
}