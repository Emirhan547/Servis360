using FluentValidation;
using Servis360.Business.Dtos.ServiceAttachmentDtos;
using Servis360.Business.Services.ServiceAttachmentServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class ServiceAttachmentEndpoints
{
    public static IEndpointRouteBuilder MapServiceAttachmentEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-requests/{serviceRequestId:guid}/attachments")
            .WithTags("Service Attachments");

        group.MapPost("/", UploadAsync)
            .DisableAntiforgery()
            .WithName("UploadServiceAttachment")
            .WithSummary("Servis talebine dosya ekler.")
            .Produces<ResultServiceAttachmentDto>(201)
            .Produces(400)
            .ProducesProblem(404);

        group.MapGet("/", GetAllAsync)
            .WithName("GetServiceAttachments")
            .WithSummary("Servis talebine eklenen dosyaları listeler.")
            .Produces<List<ResultServiceAttachmentDto>>(200)
            .ProducesProblem(404);

        group.MapGet("/{attachmentId:guid}/download", DownloadAsync)
            .WithName("DownloadServiceAttachment")
            .WithSummary("Servis talebine eklenen dosyayı indirir.")
            .Produces(200)
            .ProducesProblem(404);

        group.MapDelete("/{attachmentId:guid}", DeleteAsync)
            .WithName("DeleteServiceAttachment")
            .WithSummary("Servis talebine eklenen dosyayı siler.")
            .Produces(204)
            .ProducesProblem(404);

        return app;
    }

    private static async Task<IResult> UploadAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IFormFile file,
        IValidator<CreateServiceAttachmentDto> validator,
        IServiceAttachmentService service,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return Results.BadRequest(new
            {
                title = "Dosya yüklenemedi.",
                detail = "Lütfen geçerli bir dosya seçiniz."
            });

        await using var stream = file.OpenReadStream();

        var request = new CreateServiceAttachmentDto(
            file.FileName,
            file.ContentType,
            file.Length,
            stream);

        var validationResult = await validator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new
            {
                title = "Doğrulama başarısız.",
                errors = validationResult.Errors.Select(x => new
                {
                    propertyName = x.PropertyName,
                    errorMessage = x.ErrorMessage
                })
            });
        }

        var result = await service.CreateAsync(
            organizationId,
            serviceRequestId,
            request,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created(
            $"/api/organizations/{organizationId}/service-requests/{serviceRequestId}/attachments/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IServiceAttachmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            organizationId,
            serviceRequestId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> DownloadAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        IServiceAttachmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DownloadAsync(
            organizationId,
            serviceRequestId,
            attachmentId,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.File(
            result.Data!.Content,
            result.Data.ContentType,
            result.Data.FileName,
            enableRangeProcessing: true);
    }

    private static async Task<IResult> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        IServiceAttachmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            organizationId,
            serviceRequestId,
            attachmentId,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
}