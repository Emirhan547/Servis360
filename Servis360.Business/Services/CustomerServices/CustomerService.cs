using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.CustomerDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;

namespace Servis360.Business.Services.CustomerServices;

public sealed class CustomerService(AppDbContext context):ICustomerService
{
    public async Task<Result<ResultCustomerDto>> CreateAsync(Guid organizationId,CreateCustomerDto dto,CancellationToken cancellationToken = default)
    {
        var organization = await context.Organizations.FirstOrDefaultAsync(x => x.Id == organizationId && x.IsActive,cancellationToken);

        if (organization is null)
            return Result<ResultCustomerDto>.NotFound("Organizasyon bulunamadı veya pasif durumda.");

        var customer = new Entity.Entities.Customer
        {
            OrganizationId = organizationId,
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Address = dto.Address,
            City = dto.City,
            District = dto.District,
            IsActive = true
        };
        await context.Customers.AddAsync(customer, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Result<ResultCustomerDto>.Success(MapToDto(customer));
    }

    public async Task<Result<List<ResultCustomerDto>>> GetAllAsync(Guid organizationId,CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations.AnyAsync(x => x.Id == organizationId, cancellationToken);

        if (!organizationExists)
            return Result<List<ResultCustomerDto>>.NotFound("Organizasyon bulunamadı.");

        var customers = await context.Customers.AsNoTracking().Where(x => x.OrganizationId == organizationId).Select(x => new ResultCustomerDto(
                x.Id,
                x.Name,
                x.PhoneNumber,
                x.Email,
                x.Address,
                x.City,
                x.District,
                x.IsActive,
                x.CreatedAt))
            .ToListAsync(cancellationToken);
        return Result<List<ResultCustomerDto>>.Success(customers);
    }

    public async Task<Result<ResultCustomerDto>> GetByIdAsync(Guid organizationId,Guid customerId, CancellationToken cancellationToken = default)
    {
        var customer = await context.Customers.AsNoTracking().Where(x =>x.OrganizationId == organizationId && x.Id == customerId).Select(x => new ResultCustomerDto(
                x.Id,
                x.Name,
                x.PhoneNumber,
                x.Email,
                x.Address,
                x.City,
                x.District,
                x.IsActive,
                x.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (customer is null)
            return Result<ResultCustomerDto>.NotFound(
                "Müşteri bulunamadı.");

        return Result<ResultCustomerDto>.Success(customer);
    }

    public async Task<Result<ResultCustomerDto>> UpdateAsync(
        Guid organizationId,
        Guid customerId,
        UpdateCustomerDto dto,
        CancellationToken cancellationToken = default)
    {
        var customer = await context.Customers
            .FirstOrDefaultAsync(
                x => x.Id == customerId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (customer is null)
            return Result<ResultCustomerDto>.NotFound(
                "Müşteri bulunamadı.");

        customer.Name = dto.Name;
        customer.PhoneNumber = dto.PhoneNumber;
        customer.Email = dto.Email;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.District = dto.District;
        customer.IsActive = dto.IsActive;

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultCustomerDto>.Success(MapToDto(customer));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var customer = await context.Customers
            .FirstOrDefaultAsync(
                x => x.Id == customerId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (customer is null)
            return Result<bool>.NotFound(
                "Müşteri bulunamadı.");

        context.Customers.Remove(customer);

        await context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ResultCustomerDto MapToDto(
        Entity.Entities.Customer customer)
    {
        return new ResultCustomerDto(
            customer.Id,
            customer.Name,
            customer.PhoneNumber,
            customer.Email,
            customer.Address,
            customer.City,
            customer.District,
            customer.IsActive,
            customer.CreatedAt);
    }
}
