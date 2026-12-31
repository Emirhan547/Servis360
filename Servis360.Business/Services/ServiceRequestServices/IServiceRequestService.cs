
using Servis360.Business.Dtos.ServiceRequestDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.ServiceRequestServices;

public interface IServiceRequestService
{
    Task<Result<ResultServiceRequestDto>> CreateAsync(Guid organizationId,CreateServiceRequestDto dto,CancellationToken cancellationToken = default);
    Task<Result<List<ResultServiceRequestDto>>> GetAllAsync(Guid organizationId,CancellationToken cancellationToken = default);
    Task<Result<ResultServiceRequestDto>> GetByIdAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default);
    Task<Result<ResultServiceRequestDto>> UpdateAsync(Guid organizationId,Guid serviceRequestId, UpdateServiceRequestDto dto,CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default);
    Task<Result<ResultServiceRequestDto>> ChangeStatusAsync(Guid organizationId,Guid serviceRequestId,ChangeServiceRequestStatusDto dto,CancellationToken cancellationToken = default);
}
