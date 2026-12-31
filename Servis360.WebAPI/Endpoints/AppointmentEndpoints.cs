using Servis360.Business.Dtos.AppointmentDtos;
using Servis360.Business.Services.AppointmentServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class AppointmentEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-requests/{serviceRequestId:guid}/appointments")
            .WithTags("Appointments");

        group.MapPost("/", CreateAsync)
            .AddValidationFilter<CreateAppointmentDto>()
            .WithName("CreateAppointment")
            .WithSummary("Servis talebi için randevu oluşturur.");

        group.MapGet("/", GetByServiceRequestAsync)
            .WithName("GetServiceRequestAppointments")
            .WithSummary("Servis talebinin randevularını listeler.");

        group.MapGet("/{appointmentId:guid}", GetByIdAsync)
            .WithName("GetAppointmentById")
            .WithSummary("Randevu detayını getirir.");

        group.MapPut("/{appointmentId:guid}/reschedule", RescheduleAsync)
            .AddValidationFilter<RescheduleAppointmentDto>()
            .WithName("RescheduleAppointment")
            .WithSummary("Randevuyu yeniden planlar.");

        group.MapPatch("/{appointmentId:guid}/status", ChangeStatusAsync)
            .AddValidationFilter<ChangeAppointmentStatusDto>()
            .WithName("ChangeAppointmentStatus")
            .WithSummary("Randevu durumunu değiştirir.");

        return app;
    }

    private static async Task<IResult> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateAppointmentDto request,
        IAppointmentService service,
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
            $"/api/organizations/{organizationId}/service-requests/{serviceRequestId}/appointments/{result.Data!.Id}",
            result.Data);
    }

    private static async Task<IResult> GetByServiceRequestAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IAppointmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByServiceRequestAsync(
            organizationId,
            serviceRequestId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByIdAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid appointmentId,
        IAppointmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            organizationId,
            serviceRequestId,
            appointmentId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> RescheduleAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid appointmentId,
        RescheduleAppointmentDto request,
        IAppointmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.RescheduleAsync(
            organizationId,
            serviceRequestId,
            appointmentId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> ChangeStatusAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid appointmentId,
        ChangeAppointmentStatusDto request,
        IAppointmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ChangeStatusAsync(
            organizationId,
            serviceRequestId,
            appointmentId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }
}