using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Servis360.WebAPI.ExceptionHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger,IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception,CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
            return false;
        logger.LogError(exception,"Beklenmeyen bir hata oluştu. TraceId: {TraceId}",httpContext.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Beklenmeyen bir sunucu hatası oluştu.",
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Instance = httpContext.Request.Path
        };
        if (environment.IsDevelopment())
        {
            problemDetails.Detail = exception.Message;
        }
        problemDetails.Extensions["traceId"] =httpContext.TraceIdentifier;
        httpContext.Response.StatusCode =
    StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
