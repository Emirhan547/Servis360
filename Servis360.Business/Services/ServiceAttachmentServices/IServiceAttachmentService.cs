using Servis360.Business.Dtos.ServiceAttachmentDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.ServiceAttachmentServices;

public interface IServiceAttachmentService
{
    Task<Result<ResultServiceAttachmentDto>> CreateAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceAttachmentDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<List<ResultServiceAttachmentDto>>> GetAllAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default);

    Task<Result<ServiceAttachmentContentDto>> DownloadAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid attachmentId,
        CancellationToken cancellationToken = default);
}