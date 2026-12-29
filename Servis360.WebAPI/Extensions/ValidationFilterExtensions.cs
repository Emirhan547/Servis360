using Servis360.WebAPI.Filters;

namespace Servis360.WebAPI.Extensions;

public static class ValidationFilterExtensions
{
    public static RouteHandlerBuilder AddValidationFilter<TRequest>(this RouteHandlerBuilder builder)where TRequest : class
    {
        return builder.AddEndpointFilter<ValidationFilter<TRequest>>();
    }
}