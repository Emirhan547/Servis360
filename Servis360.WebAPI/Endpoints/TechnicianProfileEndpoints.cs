using Servis360.Business.Dtos.TechnicianProfileDtos;
using Servis360.Business.Services.TechnicianProfileServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class TechnicianProfileEndpoints
{
    public static IEndpointRouteBuilder MapTechnicianProfileEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/technicians")
            .WithTags("Technicians");

        group.MapPost("/", CreateAsync)
            .AddValidationFilter<CreateTechnicianProfileDto>()
            .WithName("CreateTechnicianProfile")
            .WithSummary("Organizasyona yeni teknisyen profili ekler.");

        group.MapGet("/", GetAllAsync)
            .WithName("GetAllTechnicians")
            .WithSummary("Organizasyonun teknisyenlerini listeler.");

        group.MapGet("/{technicianProfileId:guid}", GetByIdAsync)
            .WithName("GetTechnicianById")
            .WithSummary("Teknisyen profil detayını getirir.");

        group.MapPut("/{technicianProfileId:guid}", UpdateAsync)
            .AddValidationFilter<UpdateTechnicianProfileDto>()
            .WithName("UpdateTechnicianProfile")
            .WithSummary("Teknisyen profil bilgilerini günceller.");

        group.MapDelete("/{technicianProfileId:guid}", DeleteAsync)
            .WithName("DeleteTechnicianProfile")
            .WithSummary("Teknisyen profilini siler.");
        group.MapPatch("/{technicianProfileId:guid}/availability",
        ChangeAvailabilityAsync)
    .WithName("ChangeTechnicianAvailability")
    .WithSummary("Teknisyenin müsaitlik durumunu değiştirir.");
        return app;
    }

    private static async Task<IResult> CreateAsync(
        Guid organizationId,
        CreateTechnicianProfileDto request,
        ITechnicianProfileService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(
            organizationId,
            request,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{organizationId}/technicians/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetAllAsync(
        Guid organizationId,
        ITechnicianProfileService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            organizationId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid organizationId,
        Guid technicianProfileId,
        ITechnicianProfileService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            organizationId,
            technicianProfileId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateAsync(
        Guid organizationId,
        Guid technicianProfileId,
        UpdateTechnicianProfileDto request,
        ITechnicianProfileService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            organizationId,
            technicianProfileId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteAsync(
        Guid organizationId,
        Guid technicianProfileId,
        ITechnicianProfileService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            organizationId,
            technicianProfileId,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
    private static async Task<IResult> ChangeAvailabilityAsync(
    Guid organizationId,
    Guid technicianProfileId,
    ChangeTechnicianAvailabilityDto request,
    ITechnicianProfileService service,
    CancellationToken cancellationToken)
    {
        var result = await service.ChangeAvailabilityAsync(
            organizationId,
            technicianProfileId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }
}