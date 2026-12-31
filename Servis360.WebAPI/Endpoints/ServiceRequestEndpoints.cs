using Servis360.Business.Dtos.ServiceRequestDtos;
using Servis360.Business.Services.ServiceRequestServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class ServiceRequestEndpoints
{
    public static IEndpointRouteBuilder MapServiceRequestEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-requests")
            .WithTags("Service Requests");

        group.MapPost("/", CreateAsync)
            .AddValidationFilter<CreateServiceRequestDto>()
            .WithName("CreateServiceRequest")
            .WithSummary("Yeni servis talebi oluşturur.");

        group.MapGet("/", GetAllAsync)
            .WithName("GetAllServiceRequests")
            .WithSummary("Organizasyonun servis taleplerini listeler.");

        group.MapGet("/{serviceRequestId:guid}", GetByIdAsync)
            .WithName("GetServiceRequestById")
            .WithSummary("Servis talebi detayını getirir.");

        group.MapPut("/{serviceRequestId:guid}", UpdateAsync)
            .AddValidationFilter<UpdateServiceRequestDto>()
            .WithName("UpdateServiceRequest")
            .WithSummary("Servis talebini günceller.");

        group.MapDelete("/{serviceRequestId:guid}", DeleteAsync)
            .WithName("DeleteServiceRequest")
            .WithSummary("Servis talebini siler.");

        group.MapPatch("/{serviceRequestId:guid}/status", ChangeStatusAsync)
    .AddValidationFilter<ChangeServiceRequestStatusDto>()
    .WithName("ChangeServiceRequestStatus")
    .WithSummary("Servis talebinin durumunu değiştirir.")
    .Produces<ResultServiceRequestDto>(200)
    .Produces(400)
    .ProducesProblem(404)
    .ProducesProblem(409);
        return app;
    }

    private static async Task<IResult> CreateAsync(
        Guid organizationId,
        CreateServiceRequestDto request,
        IServiceRequestService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(
            organizationId, request, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{organizationId}/service-requests/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetAllAsync(
        Guid organizationId,
        IServiceRequestService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            organizationId, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IServiceRequestService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            organizationId, serviceRequestId, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        UpdateServiceRequestDto request,
        IServiceRequestService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            organizationId, serviceRequestId, request, cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IServiceRequestService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            organizationId, serviceRequestId, cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
    private static async Task<IResult> ChangeStatusAsync(
    Guid organizationId,
    Guid serviceRequestId,
    ChangeServiceRequestStatusDto request,
    IServiceRequestService service,
    CancellationToken cancellationToken)
    {
        var result = await service.ChangeStatusAsync(
            organizationId,
            serviceRequestId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }
}