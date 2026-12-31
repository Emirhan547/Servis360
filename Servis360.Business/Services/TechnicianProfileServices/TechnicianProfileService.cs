using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.TechnicianProfileDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;

namespace Servis360.Business.Services.TechnicianProfileServices;

public sealed class TechnicianProfileService(AppDbContext context)
    : ITechnicianProfileService
{
    public async Task<Result<ResultTechnicianProfileDto>> CreateAsync(
        Guid organizationId,
        CreateTechnicianProfileDto dto,
        CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations
            .AnyAsync(
                x => x.Id == organizationId && x.IsActive,
                cancellationToken);

        if (!organizationExists)
            return Result<ResultTechnicianProfileDto>.NotFound(
                "Organizasyon bulunamadı veya pasif durumda.");

        var user = await context.Users
            .FirstOrDefaultAsync(
                x => x.Id == dto.AppUserId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (user is null)
            return Result<ResultTechnicianProfileDto>.NotFound(
                "Kullanıcı bulunamadı veya bu organizasyona ait değil.");

        if (!user.IsActive)
            return Result<ResultTechnicianProfileDto>.Conflict(
                "Pasif durumdaki kullanıcıya teknisyen profili oluşturulamaz.");

        var profileExists = await context.TechnicianProfiles
            .AnyAsync(
                x => x.AppUserId == dto.AppUserId,
                cancellationToken);

        if (profileExists)
            return Result<ResultTechnicianProfileDto>.Conflict(
                "Bu kullanıcının zaten bir teknisyen profili bulunuyor.");

        var technicianProfile = new TechnicianProfile
        {
            AppUserId = user.Id,
            EmployeeNumber = dto.EmployeeNumber,
            Specialization = dto.Specialization,
            IsAvailable = true
        };

        await context.TechnicianProfiles.AddAsync(
            technicianProfile, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultTechnicianProfileDto>.Success(
            MapToDto(technicianProfile, user));
    }

    public async Task<Result<List<ResultTechnicianProfileDto>>> GetAllAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations
            .AnyAsync(x => x.Id == organizationId, cancellationToken);

        if (!organizationExists)
            return Result<List<ResultTechnicianProfileDto>>.NotFound(
                "Organizasyon bulunamadı.");

        var technicians = await context.TechnicianProfiles
            .AsNoTracking()
            .Where(x => x.AppUser.OrganizationId == organizationId)
            .OrderBy(x => x.AppUser.FirstName)
            .ThenBy(x => x.AppUser.LastName)
            .Select(x => new ResultTechnicianProfileDto(
                x.Id,
                x.AppUserId,
                x.AppUser.FirstName,
                x.AppUser.LastName,
                x.AppUser.Email,
                x.AppUser.PhoneNumber,
                x.EmployeeNumber,
                x.Specialization,
                x.IsAvailable,
                x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<ResultTechnicianProfileDto>>.Success(technicians);
    }

    public async Task<Result<ResultTechnicianProfileDto>> GetByIdAsync(
        Guid organizationId,
        Guid technicianProfileId,
        CancellationToken cancellationToken = default)
    {
        var technician = await context.TechnicianProfiles
            .AsNoTracking()
            .Where(x =>
                x.Id == technicianProfileId &&
                x.AppUser.OrganizationId == organizationId)
            .Select(x => new ResultTechnicianProfileDto(
                x.Id,
                x.AppUserId,
                x.AppUser.FirstName,
                x.AppUser.LastName,
                x.AppUser.Email,
                x.AppUser.PhoneNumber,
                x.EmployeeNumber,
                x.Specialization,
                x.IsAvailable,
                x.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (technician is null)
            return Result<ResultTechnicianProfileDto>.NotFound(
                "Teknisyen profili bulunamadı.");

        return Result<ResultTechnicianProfileDto>.Success(technician);
    }

    public async Task<Result<ResultTechnicianProfileDto>> UpdateAsync(
        Guid organizationId,
        Guid technicianProfileId,
        UpdateTechnicianProfileDto dto,
        CancellationToken cancellationToken = default)
    {
        var technician = await context.TechnicianProfiles
            .Include(x => x.AppUser)
            .FirstOrDefaultAsync(
                x => x.Id == technicianProfileId &&
                     x.AppUser.OrganizationId == organizationId,
                cancellationToken);

        if (technician is null)
            return Result<ResultTechnicianProfileDto>.NotFound(
                "Teknisyen profili bulunamadı.");

        technician.EmployeeNumber = dto.EmployeeNumber;
        technician.Specialization = dto.Specialization;

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultTechnicianProfileDto>.Success(
            MapToDto(technician, technician.AppUser));
    }

    public async Task<Result<bool>> DeleteAsync(
        Guid organizationId,
        Guid technicianProfileId,
        CancellationToken cancellationToken = default)
    {
        var technician = await context.TechnicianProfiles
            .FirstOrDefaultAsync(
                x => x.Id == technicianProfileId &&
                     x.AppUser.OrganizationId == organizationId,
                cancellationToken);

        if (technician is null)
            return Result<bool>.NotFound(
                "Teknisyen profili bulunamadı.");

        var hasActiveAssignment = await context.ServiceAssignments
            .AnyAsync(
                x => x.TechnicianProfileId == technicianProfileId &&
                     x.UnassignedAt == null,
                cancellationToken);

        if (hasActiveAssignment)
            return Result<bool>.Conflict(
                "Aktif servis ataması bulunan teknisyenin profili silinemez.");

        context.TechnicianProfiles.Remove(technician);

        await context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ResultTechnicianProfileDto MapToDto(
        TechnicianProfile technician,
        AppUser user)
    {
        return new ResultTechnicianProfileDto(
            technician.Id,
            technician.AppUserId,
            user.FirstName,
            user.LastName,
            user.Email,
            user.PhoneNumber,
            technician.EmployeeNumber,
            technician.Specialization,
            technician.IsAvailable,
            technician.CreatedAt);
    }
    public async Task<Result<ResultTechnicianProfileDto>> ChangeAvailabilityAsync(
    Guid organizationId,
    Guid technicianProfileId,
    ChangeTechnicianAvailabilityDto dto,
    CancellationToken cancellationToken = default)
    {
        var technician = await context.TechnicianProfiles
            .Include(x => x.AppUser)
            .FirstOrDefaultAsync(
                x => x.Id == technicianProfileId &&
                     x.AppUser.OrganizationId == organizationId,
                cancellationToken);

        if (technician is null)
            return Result<ResultTechnicianProfileDto>.NotFound(
                "Teknisyen profili bulunamadı.");

        if (dto.IsAvailable && !technician.AppUser.IsActive)
            return Result<ResultTechnicianProfileDto>.Conflict(
                "Pasif kullanıcı hesabına sahip teknisyen müsait olarak işaretlenemez.");

        technician.IsAvailable = dto.IsAvailable;

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultTechnicianProfileDto>.Success(
            MapToDto(technician, technician.AppUser));
    }
}