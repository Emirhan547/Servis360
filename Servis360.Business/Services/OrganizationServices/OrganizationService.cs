using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.OrganizationDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;

namespace Servis360.Business.Services.OrganizationServices;

public sealed class OrganizationService(AppDbContext context): IOrganizationService
{
    public async Task<Result<Guid>> CreateAsync(CreateOrganizationDto request,CancellationToken cancellationToken)
    {
        var taxNumberExists = await context.Organizations.AnyAsync(x => x.TaxNumber == request.TaxNumber,cancellationToken);

        if (taxNumberExists)
        {
            return Result<Guid>.Conflict("Bu vergi numarasıyla kayıtlı bir organizasyon zaten mevcut.");
        }

        var organization = new Organization
        {
            Name = request.Name,
            TaxNumber = request.TaxNumber,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            Address = request.Address,
            City = request.City,
            District = request.District,
            IsActive = true
        };
        await context.Organizations.AddAsync(organization, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(organization.Id);
    }

    public async Task<Result<IReadOnlyList<ResultOrganizationDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var organizations = await context.Organizations.AsNoTracking().OrderBy(x => x.Name).Select(x => new ResultOrganizationDto(
                x.Id,
                x.Name,
                x.TaxNumber,
                x.PhoneNumber,
                x.Email,
                x.Address,
                x.City,
                x.District,
                x.IsActive,
                x.CreatedAt))
            .ToListAsync(cancellationToken);
        return Result<IReadOnlyList<ResultOrganizationDto>>.Success(organizations);
    }

    public async Task<Result<ResultOrganizationDto>> GetByIdAsync(Guid id,CancellationToken cancellationToken)
    {
        var organization = await context.Organizations.AsNoTracking().Where(x => x.Id == id).Select(x => new ResultOrganizationDto(
                x.Id,
                x.Name,
                x.TaxNumber,
                x.PhoneNumber,
                x.Email,
                x.Address,
                x.City,
                x.District,
                x.IsActive,
                x.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (organization is null)
        {
            return Result<ResultOrganizationDto>.NotFound("Organizasyon bulunamadı.");
        }
        return Result<ResultOrganizationDto>.Success(organization);
    }

    public async Task<Result<Guid>> UpdateAsync(Guid id,UpdateOrganizationDto request,CancellationToken cancellationToken)
    {
        var organization = await context.Organizations.FirstOrDefaultAsync(x => x.Id == id,cancellationToken);
        if (organization is null)
        {
            return Result<Guid>.NotFound("Organizasyon bulunamadı.");
        }
        var taxNumberExists = await context.Organizations.AnyAsync(x => x.Id != id && x.TaxNumber == request.TaxNumber,cancellationToken);
        if (taxNumberExists)
        {
            return Result<Guid>.Conflict("Bu vergi numarası başka bir organizasyon tarafından kullanılıyor.");
        }
        organization.Name = request.Name;
        organization.TaxNumber = request.TaxNumber;
        organization.PhoneNumber = request.PhoneNumber;
        organization.Email = request.Email;
        organization.Address = request.Address;
        organization.City = request.City;
        organization.District = request.District;
        organization.IsActive = request.IsActive;
        await context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(organization.Id);
    }

    public async Task<Result<Guid>> DeleteAsync(Guid id,CancellationToken cancellationToken)
    {
        var organization = await context.Organizations.FirstOrDefaultAsync(x => x.Id == id,cancellationToken);
        if (organization is null)
        {
            return Result<Guid>.NotFound("Organizasyon bulunamadı.");
        }
        context.Organizations.Remove(organization);
        await context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(organization.Id);
    }
}