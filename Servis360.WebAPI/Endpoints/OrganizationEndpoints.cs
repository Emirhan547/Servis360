using Servis360.Business.Dtos.OrganizationDtos;
using Servis360.Business.Services.OrganizationServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class OrganizationEndpoints
{
    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/organizations").WithTags("Organizations");

        group.MapPost("/", CreateAsync).AddValidationFilter<CreateOrganizationDto>().WithName("CreateOrganization").WithSummary("Yeni organizasyon oluşturur.");

        group.MapGet("/", GetAllAsync)
            .WithName("GetAllOrganizations")
            .WithSummary("Tüm organizasyonları listeler.");

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetOrganizationById")
            .WithSummary("Organizasyon detayını getirir.");

        group.MapPut("/{id:guid}", UpdateAsync)
            .AddValidationFilter<UpdateOrganizationDto>()
            .WithName("UpdateOrganization")
            .WithSummary("Organizasyon bilgilerini günceller.");

        group.MapDelete("/{id:guid}", DeleteAsync)
            .WithName("DeleteOrganization")
            .WithSummary("Organizasyonu siler.");

        return app;
    }

    private static async Task<IResult> CreateAsync(
        CreateOrganizationDto request,
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.CreateAsync(
            request, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{result.Data}",
            new { id = result.Data });
    }

    private static async Task<IResult> GetAllAsync(
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.GetAllAsync(cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid id,
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.GetByIdAsync(
            id, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateAsync(
        Guid id,
        UpdateOrganizationDto request,
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.UpdateAsync(
            id, request, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteAsync(
        Guid id,
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var result = await organizationService.DeleteAsync(
            id, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
}