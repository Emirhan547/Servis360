using Servis360.Business.Dtos.CustomerDtos;
using Servis360.Business.Services.CustomerServices;
using Servis360.WebAPI.Extensions;

namespace Servis360.WebAPI.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/organizations/{organizationId:guid}/customers").WithTags("Customers");
        group.MapPost("/", async (Guid organizationId,CreateCustomerDto dto,ICustomerService customerService,
            CancellationToken cancellationToken) =>
        {
            var result = await customerService.CreateAsync(organizationId, dto, cancellationToken);

            return result.ToHttpResult();
        })
        .AddValidationFilter<CreateCustomerDto>()
        .WithName("CreateCustomer")
        .Produces(201)
        .ProducesValidationProblem(400)
        .ProducesProblem(404);

        group.MapGet("/", async (Guid organizationId,ICustomerService customerService,CancellationToken cancellationToken) =>
        {
            var result = await customerService.GetAllAsync(organizationId, cancellationToken);

            return result.ToHttpResult();
        })
        .WithName("GetCustomers")
        .Produces(200)
        .ProducesProblem(404);

        group.MapGet("/{customerId:guid}", async (Guid organizationId,Guid customerId,ICustomerService customerService,
            CancellationToken cancellationToken) =>
        {
            var result = await customerService.GetByIdAsync(organizationId, customerId, cancellationToken);

            return result.ToHttpResult();
        })
        .WithName("GetCustomerById")
        .Produces(200)
        .ProducesProblem(404);

        group.MapPut("/{customerId:guid}", async (Guid organizationId,Guid customerId,UpdateCustomerDto dto,
            ICustomerService customerService,
            CancellationToken cancellationToken) =>
        {
            var result = await customerService.UpdateAsync(organizationId, customerId, dto, cancellationToken);

            return result.ToHttpResult();
        })
        .AddValidationFilter<UpdateCustomerDto>()
        .WithName("UpdateCustomer")
        .Produces(200)
        .ProducesValidationProblem(400)
        .ProducesProblem(404);

        group.MapDelete("/{customerId:guid}", async (Guid organizationId,Guid customerId,ICustomerService customerService,
            CancellationToken cancellationToken) =>
        {
            var result = await customerService.DeleteAsync(organizationId, customerId, cancellationToken);

            return result.ToHttpResult();
        })
        .WithName("DeleteCustomer")
        .Produces(200)
        .ProducesProblem(404);
    }
}