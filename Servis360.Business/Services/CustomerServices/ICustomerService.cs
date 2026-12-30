
using Servis360.Business.Dtos.CustomerDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.CustomerServices;

public interface ICustomerService
{
    Task<Result<ResultCustomerDto>> CreateAsync(Guid organizationId,CreateCustomerDto dto,CancellationToken cancellationToken = default);
    Task<Result<List<ResultCustomerDto>>> GetAllAsync(Guid organizationId,CancellationToken cancellationToken = default);
    Task<Result<ResultCustomerDto>> GetByIdAsync(Guid organizationId,Guid customerId,CancellationToken cancellationToken = default);
    Task<Result<ResultCustomerDto>> UpdateAsync(Guid organizationId,Guid customerId,UpdateCustomerDto dto,CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(Guid organizationId,Guid customerId,CancellationToken cancellationToken = default);
}
