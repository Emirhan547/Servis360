using Servis360.Business.Dtos.ServiceCategoryDtos;
using Servis360.Business.Services.ServiceCategoryServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class ServiceCategoryEndpoints
{
    public static IEndpointRouteBuilder MapServiceCategoryEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-categories")
            .WithTags("Service Categories");

        group.MapPost("/", CreateAsync)
            .AddValidationFilter<CreateServiceCategoryDto>()
            .WithName("CreateServiceCategory")
            .WithSummary("Organizasyona yeni hizmet kategorisi ekler.");

        group.MapGet("/", GetAllAsync)
            .WithName("GetAllServiceCategories")
            .WithSummary("Organizasyonun hizmet kategorilerini listeler.");

        group.MapGet("/{categoryId:guid}", GetByIdAsync)
            .WithName("GetServiceCategoryById")
            .WithSummary("Hizmet kategorisi detayını getirir.");

        group.MapPut("/{categoryId:guid}", UpdateAsync)
            .AddValidationFilter<UpdateServiceCategoryDto>()
            .WithName("UpdateServiceCategory")
            .WithSummary("Hizmet kategorisini günceller.");

        group.MapDelete("/{categoryId:guid}", DeleteAsync)
            .WithName("DeleteServiceCategory")
            .WithSummary("Hizmet kategorisini siler.");

        return app;
    }

    private static async Task<IResult> CreateAsync(
        Guid organizationId,
        CreateServiceCategoryDto request,
        IServiceCategoryService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(
            organizationId, request, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{organizationId}/service-categories/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetAllAsync(
        Guid organizationId,
        IServiceCategoryService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            organizationId, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid organizationId,
        Guid categoryId,
        IServiceCategoryService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            organizationId, categoryId, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateAsync(
        Guid organizationId,
        Guid categoryId,
        UpdateServiceCategoryDto request,
        IServiceCategoryService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            organizationId, categoryId, request, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteAsync(
        Guid organizationId,
        Guid categoryId,
        IServiceCategoryService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            organizationId, categoryId, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
}