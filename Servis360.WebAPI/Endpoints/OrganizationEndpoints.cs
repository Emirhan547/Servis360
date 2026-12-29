using Servis360.Business.Dtos.OrganizationDtos;
using Servis360.Business.Services;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class OrganizationEndpoints
{
    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/organizations").WithTags("Organizations");

        group.MapPost("/", CreateAsync).AddValidationFilter<CreateOrganizationDto>()
            .WithName("CreateOrganization")
            .WithSummary("Yeni organizasyon oluşturur.");

        return app;
    }

    private static async Task<IResult> CreateAsync(CreateOrganizationDto request,IOrganizationService organizationService,CancellationToken cancellationToken)
    {
        var result = await organizationService.CreateAsync(request,cancellationToken);

        if (result.IsFailure)
            return result.ToHttpResult();

        return Results.Created($"/api/organizations/{result.Data}",new { id = result.Data });
    }
}