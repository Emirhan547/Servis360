using Servis360.Business.Dtos.ServiceAssignmentDtos;
using Servis360.Business.Services.ServiceAssignmentServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class ServiceAssignmentEndpoints
{
    public static IEndpointRouteBuilder MapServiceAssignmentEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(
                "/api/organizations/{organizationId:guid}/service-requests/{serviceRequestId:guid}/assignments")
            .WithTags("Service Assignments");

        group.MapPost("/", AssignAsync)
            .AddValidationFilter<CreateServiceAssignmentDto>()
            .WithName("AssignTechnician")
            .WithSummary("Servis talebine teknisyen atar.")
            .Produces(200)
            .Produces(400)
            .ProducesProblem(404)
            .ProducesProblem(409);

        group.MapGet("/", GetByServiceRequestAsync)
            .WithName("GetServiceRequestAssignments")
            .WithSummary("Servis talebinin atama geçmişini listeler.")
            .Produces(200)
            .ProducesProblem(404);

        group.MapDelete("/{assignmentId:guid}", UnassignAsync)
            .WithName("UnassignTechnician")
            .WithSummary("Servis talebindeki aktif teknisyen atamasını kaldırır.")
            .Produces(204)
            .ProducesProblem(404)
            .ProducesProblem(409);

        return app;
    }

    private static async Task<IResult> AssignAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceAssignmentDto request,
        IServiceAssignmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.AssignAsync(
            organizationId,
            serviceRequestId,
            request,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> GetByServiceRequestAsync(
        Guid organizationId,
        Guid serviceRequestId,
        IServiceAssignmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByServiceRequestAsync(
            organizationId,
            serviceRequestId,
            cancellationToken);

        return result.ToHttpResult();
    }

    private static async Task<IResult> UnassignAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid assignmentId,
        IServiceAssignmentService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UnassignAsync(
            organizationId,
            serviceRequestId,
            assignmentId,
            cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.NoContent();
    }
}