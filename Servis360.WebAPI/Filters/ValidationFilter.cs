using FluentValidation;

namespace Servis360.WebAPI.Filters;

public sealed class ValidationFilter<TRequest>(
    IValidator<TRequest> validator) : IEndpointFilter
    where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var request = context.Arguments
            .OfType<TRequest>()
            .FirstOrDefault();

        if (request is null)
        {
            return Results.BadRequest(new
            {
                title = "Doğrulama başarısız.",
                errors = new[]
                {
                    new
                    {
                        propertyName = "Request",
                        errorMessage = "İstek verisi boş olamaz."
                    }
                }
            });
        }

        var validationResult = await validator.ValidateAsync(
            request,
            context.HttpContext.RequestAborted);

        if (validationResult.IsValid)
            return await next(context);

        var errors = validationResult.Errors
            .Select(x => new
            {
                propertyName = x.PropertyName,
                errorMessage = x.ErrorMessage
            });

        return Results.BadRequest(new
        {
            title = "Doğrulama başarısız.",
            errors
        });
    }
}