using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Servis360.DataAccess.Context;
using Servis360.DataAccess.Interceptors;
using Servis360.DataAccess.Storage;
using Servis360.Entity.Entities;

namespace Servis360.DataAccess.Extensions;

public static class DataAccessServiceRegistration
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<AuditingSaveChangesInterceptor>();
        services.AddScoped<SoftDeleteSaveChangesInterceptor>();

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var connectionString =
                configuration.GetConnectionString("DefaultConnection");

            options.UseSqlServer(connectionString);

            options.AddInterceptors(
                serviceProvider.GetRequiredService<SoftDeleteSaveChangesInterceptor>(),
                serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>());
        });

        services.AddIdentityCore<AppUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();
        services.AddSingleton<IFileStorageService, LocalFileStorageService>();
        return services;
    }
}