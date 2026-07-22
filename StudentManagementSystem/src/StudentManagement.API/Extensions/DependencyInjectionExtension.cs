using FluentValidation;
using StudentManagement.Application.Helper;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;
using StudentManagement.Application.Validators;
using StudentManagement.Domain.Interfaces;
using StudentManagement.Infrastructure.Persistence.Repositories;

namespace StudentManagement.API.Extensions;

/// <summary>
/// Extension methods for registering application and infrastructure services
/// with the dependency injection container.
/// </summary>
public static class DependencyInjectionExtension
{
    public static IServiceCollection ConfigureDependency(this IServiceCollection services, IConfiguration configuration)

    {
        // ── FluentValidation ─────────────────────────────────────────
        services.AddValidatorsFromAssemblyContaining<StudentRequestDtoValidator>();

        // ── Application services ─────────────────────────────────────
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IAuthService, AuthService>();

        // ── Infrastructure ──────────────────────────────────────────
        services.AddScoped(typeof(IRepository<>), typeof(RepositoryManager<>));

        services.AddSingleton<ILoggerService, LoggerService>();

        services.AddHttpContextAccessor();



        return services;
    }
}
