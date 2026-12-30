using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.ServiceCategoryDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;

namespace Servis360.Business.Services.ServiceCategoryServices;

public sealed class ServiceCategoryService(AppDbContext context)
    : IServiceCategoryService
{
    public async Task<Result<ResultServiceCategoryDto>> CreateAsync(
        Guid organizationId,
        CreateServiceCategoryDto dto,
        CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations
            .AnyAsync(
                x => x.Id == organizationId && x.IsActive,
                cancellationToken);

        if (!organizationExists)
            return Result<ResultServiceCategoryDto>.NotFound(
                "Organizasyon bulunamadı veya pasif durumda.");

        var categoryExists = await context.ServiceCategories
            .AnyAsync(
                x => x.OrganizationId == organizationId &&
                     x.Name == dto.Name,
                cancellationToken);

        if (categoryExists)
            return Result<ResultServiceCategoryDto>.Conflict(
                "Bu organizasyonda aynı isimde bir kategori zaten mevcut.");

        var category = new ServiceCategory
        {
            OrganizationId = organizationId,
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true
        };

        await context.ServiceCategories.AddAsync(
            category, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceCategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<List<ResultServiceCategoryDto>>> GetAllAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations
            .AnyAsync(x => x.Id == organizationId, cancellationToken);

        if (!organizationExists)
            return Result<List<ResultServiceCategoryDto>>.NotFound(
                "Organizasyon bulunamadı.");

        var categories = await context.ServiceCategories
            .AsNoTracking()
            .Where(x => x.OrganizationId == organizationId)
            .Select(x => new ResultServiceCategoryDto(
                x.Id,
                x.Name,
                x.Description,
                x.IsActive,
                x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<ResultServiceCategoryDto>>.Success(categories);
    }

    public async Task<Result<ResultServiceCategoryDto>> GetByIdAsync(
        Guid organizationId,
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await context.ServiceCategories
            .AsNoTracking()
            .Where(x =>
                x.OrganizationId == organizationId &&
                x.Id == categoryId)
            .Select(x => new ResultServiceCategoryDto(
                x.Id,
                x.Name,
                x.Description,
                x.IsActive,
                x.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return Result<ResultServiceCategoryDto>.NotFound(
                "Hizmet kategorisi bulunamadı.");

        return Result<ResultServiceCategoryDto>.Success(category);
    }

    public async Task<Result<ResultServiceCategoryDto>> UpdateAsync(
        Guid organizationId,
        Guid categoryId,
        UpdateServiceCategoryDto dto,
        CancellationToken cancellationToken = default)
    {
        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(
                x => x.Id == categoryId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (category is null)
            return Result<ResultServiceCategoryDto>.NotFound(
                "Hizmet kategorisi bulunamadı.");

        var categoryExists = await context.ServiceCategories
            .AnyAsync(
                x => x.OrganizationId == organizationId &&
                     x.Id != categoryId &&
                     x.Name == dto.Name,
                cancellationToken);

        if (categoryExists)
            return Result<ResultServiceCategoryDto>.Conflict(
                "Bu organizasyonda aynı isimde başka bir kategori mevcut.");

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceCategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await context.ServiceCategories
            .FirstOrDefaultAsync(
                x => x.Id == categoryId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (category is null)
            return Result<bool>.NotFound(
                "Hizmet kategorisi bulunamadı.");

        context.ServiceCategories.Remove(category);

        await context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ResultServiceCategoryDto MapToDto(
        ServiceCategory category)
    {
        return new ResultServiceCategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAt);
    }
}