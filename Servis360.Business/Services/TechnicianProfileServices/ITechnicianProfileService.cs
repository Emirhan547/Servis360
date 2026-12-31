using Servis360.Business.Dtos.TechnicianProfileDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.TechnicianProfileServices;

public interface ITechnicianProfileService
{
    Task<Result<ResultTechnicianProfileDto>> CreateAsync(
        Guid organizationId,
        CreateTechnicianProfileDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<List<ResultTechnicianProfileDto>>> GetAllAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultTechnicianProfileDto>> GetByIdAsync(
        Guid organizationId,
        Guid technicianProfileId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultTechnicianProfileDto>> UpdateAsync(
        Guid organizationId,
        Guid technicianProfileId,
        UpdateTechnicianProfileDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid technicianProfileId,
        CancellationToken cancellationToken = default);

    Task<Result<ResultTechnicianProfileDto>> ChangeAvailabilityAsync(
    Guid organizationId,
    Guid technicianProfileId,
    ChangeTechnicianAvailabilityDto dto,
    CancellationToken cancellationToken = default);
}