using Servis360.Business.Dtos.OrganizationDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.OrganizationServices;

public interface IOrganizationService
{
    Task<Result<Guid>> CreateAsync(CreateOrganizationDto request,CancellationToken cancellationToken);
    Task<Result<IReadOnlyList<ResultOrganizationDto>>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<ResultOrganizationDto>> GetByIdAsync( Guid id,CancellationToken cancellationToken);
    Task<Result<Guid>> UpdateAsync(Guid id,UpdateOrganizationDto request,CancellationToken cancellationToken);
    Task<Result<Guid>> DeleteAsync(Guid id,CancellationToken cancellationToken);
}
