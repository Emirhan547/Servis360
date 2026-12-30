using Servis360.Business.Dtos.ServiceCategoryDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.ServiceCategoryServices;

public interface IServiceCategoryService
{
    Task<Result<ResultServiceCategoryDto>> CreateAsync(
        Guid organizationId,
        CreateServiceCategoryDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<List<ResultServiceCategoryDto>>> GetAllAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultServiceCategoryDto>> GetByIdAsync(
        Guid organizationId,
        Guid categoryId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultServiceCategoryDto>> UpdateAsync(
        Guid organizationId,
        Guid categoryId,
        UpdateServiceCategoryDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid categoryId,
        CancellationToken cancellationToken = default);
}