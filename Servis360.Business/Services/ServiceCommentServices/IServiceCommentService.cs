using Servis360.Business.Dtos.ServiceCommentDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.ServiceCommentServices;

public interface IServiceCommentService
{
    Task<Result<ResultServiceCommentDto>> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceCommentDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<List<ResultServiceCommentDto>>> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultServiceCommentDto>> GetByIdAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultServiceCommentDto>> UpdateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        UpdateServiceCommentDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid commentId,
        CancellationToken cancellationToken = default);
}