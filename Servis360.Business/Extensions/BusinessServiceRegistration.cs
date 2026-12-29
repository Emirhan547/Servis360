using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Servis360.Business.Services;

namespace Servis360.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(BusinessServiceRegistration).Assembly);
        services.AddScoped<IOrganizationService, OrganizationService>();
        return services;
    }
}