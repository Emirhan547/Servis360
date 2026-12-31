using Servis360.Business.Dtos.ServiceCommentDtos;
using Servis360.Business.Services.ServiceCommentServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class ServiceCommentEndpoints
{
    public static IEndpointRouteBuilder MapServiceCommentEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-requests/{serviceRequestId:guid}/comments")
            .WithTags("Service Comments");

        group.MapPost("/", CreateAsync)
            .AddValidationFilter<CreateServiceCommentDto>()
            .WithName("CreateServiceComment")
            .WithSummary("Servis talebine yorum ekler.");

        group.MapGet("/", GetAllAsync)
            .WithName("GetServiceComments")
            .WithSummary("Servis talebinin yorumlarını listeler.");

        group.MapGet("/{commentId:guid}", GetByIdAsync)
            .WithName("GetServiceCommentById")
            .WithSummary("Yorum detayını getirir.");

        group.MapPut("/{commentId:guid}", UpdateAsync)
            .AddValidationFilter<UpdateServiceCommentDto>()
            .WithName("UpdateServiceComment")
            .WithSummary("Kullanıcının kendi yorumunu günceller.");

        group.MapDelete("/{commentId:guid}", DeleteAsync)
            .WithName("DeleteServiceComment")
            .WithSummary("Kullanıcının kendi yorumunu siler.");

        return app;
    }

    private static async Task<IResult> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceCommentDto request,
        IServiceCommentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(
            organizationId,
            serviceRequestId,
            request,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{organizationId}/service-requests/{serviceRequestId}/comments/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IServiceCommentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            organizationId,
            serviceRequestId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        IServiceCommentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            organizationId,
            serviceRequestId,
            commentId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        UpdateServiceCommentDto request,
        IServiceCommentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            organizationId,
            serviceRequestId,
            commentId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        IServiceCommentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            organizationId,
            serviceRequestId,
            commentId,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
}