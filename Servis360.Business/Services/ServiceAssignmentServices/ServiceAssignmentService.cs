

using Servis360.Business.Dtos.ServiceAssignmentDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.ServiceAssignmentServices;

public interface IServiceAssignmentService
{
    Task<Result<ResultServiceAssignmentDto>> AssignAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceAssignmentDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<List<ResultServiceAssignmentDto>>> GetByServiceRequestAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> UnassignAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid assignmentId,
        CancellationToken cancellationToken = default);
}
