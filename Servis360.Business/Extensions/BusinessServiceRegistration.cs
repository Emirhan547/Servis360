using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Servis360.Business.Services.AppointmentServices;
using Servis360.Business.Services.CustomerServices;
using Servis360.Business.Services.OrganizationServices;
using Servis360.Business.Services.ServiceAssignmentServices;
using Servis360.Business.Services.ServiceCategoryServices;
using Servis360.Business.Services.ServiceRequestServices;

namespace Servis360.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(BusinessServiceRegistration).Assembly);
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IServiceCategoryService, ServiceCategoryService>();
        services.AddScoped<IServiceRequestService, ServiceRequestService>();
        services.AddScoped<IServiceAssignmentService, ServiceAssignmentService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        return services;
    }
}