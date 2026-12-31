using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.ServiceAssignmentDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Services.ServiceAssignmentServices;

public sealed class ServiceAssignmentService(AppDbContext context)
    : IServiceAssignmentService
{
    public async Task<Result<ResultServiceAssignmentDto>> AssignAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CreateServiceAssignmentDto dto,
        CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations
            .AnyAsync(
                x => x.Id == organizationId && x.IsActive,
                cancellationToken);

        if (!organizationExists)
            return Result<ResultServiceAssignmentDto>.NotFound(
                "Organizasyon bulunamadı veya pasif durumda.");

        var serviceRequest = await context.ServiceRequests
            .FirstOrDefaultAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (serviceRequest is null)
            return Result<ResultServiceAssignmentDto>.NotFound(
                "Servis talebi bulunamadı.");

        if (serviceRequest.Status != ServiceRequestStatus.Pending)
            return Result<ResultServiceAssignmentDto>.Conflict(
                "Yalnızca bekleyen servis taleplerine teknisyen atanabilir.");

        var activeAssignmentExists = await context.ServiceAssignments
            .AnyAsync(
                x => x.ServiceRequestId == serviceRequestId &&
                     x.UnassignedAt == null,
                cancellationToken);

        if (activeAssignmentExists)
            return Result<ResultServiceAssignmentDto>.Conflict(
                "Bu servis talebinin zaten aktif bir teknisyen ataması var.");

        var technician = await context.TechnicianProfiles
            .Include(x => x.AppUser)
            .FirstOrDefaultAsync(
                x => x.Id == dto.TechnicianProfileId &&
                     x.AppUser.OrganizationId == organizationId,
                cancellationToken);

        if (technician is null)
            return Result<ResultServiceAssignmentDto>.NotFound(
                "Teknisyen bulunamadı.");

        if (!technician.AppUser.IsActive)
            return Result<ResultServiceAssignmentDto>.Conflict(
                "Pasif durumdaki teknisyene atama yapılamaz.");

        if (!technician.IsAvailable)
            return Result<ResultServiceAssignmentDto>.Conflict(
                "Seçilen teknisyen şu anda müsait değil.");

        var assignment = new ServiceAssignment
        {
            ServiceRequestId = serviceRequestId,
            TechnicianProfileId = technician.Id,
            Notes = dto.Notes
        };

        var previousStatus = serviceRequest.Status;

        serviceRequest.Status = ServiceRequestStatus.Assigned;
        technician.IsAvailable = false;

        var statusHistory = new ServiceStatusHistory
        {
            ServiceRequestId = serviceRequest.Id,
            PreviousStatus = previousStatus,
            NewStatus = ServiceRequestStatus.Assigned,
            Note = dto.Notes ?? "Teknisyen ataması gerçekleştirildi."
        };

        await context.ServiceAssignments.AddAsync(
            assignment, cancellationToken);

        await context.ServiceStatusHistories.AddAsync(
            statusHistory, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceAssignmentDto>.Success(
            MapToDto(
                assignment,
                serviceRequest.RequestNumber,
                technician));
    }

    public async Task<Result<List<ResultServiceAssignmentDto>>> GetByServiceRequestAsync(
        Guid organizationId,
        Guid serviceRequestId,
        CancellationToken cancellationToken = default)
    {
        var serviceRequestExists = await context.ServiceRequests
            .AnyAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (!serviceRequestExists)
            return Result<List<ResultServiceAssignmentDto>>.NotFound(
                "Servis talebi bulunamadı.");

        var assignments = await context.ServiceAssignments
            .AsNoTracking()
            .Where(x =>
                x.ServiceRequestId == serviceRequestId &&
                x.ServiceRequest.OrganizationId == organizationId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ResultServiceAssignmentDto(
                x.Id,
                x.ServiceRequestId,
                x.ServiceRequest.RequestNumber,
                x.TechnicianProfileId,
                x.TechnicianProfile.AppUser.FirstName + " " +
                x.TechnicianProfile.AppUser.LastName,
                x.TechnicianProfile.EmployeeNumber,
                x.TechnicianProfile.Specialization,
                x.Notes,
                x.CreatedAt,
                x.UnassignedAt))
            .ToListAsync(cancellationToken);

        return Result<List<ResultServiceAssignmentDto>>.Success(assignments);
    }

    public async Task<Result<bool>> UnassignAsync(
    Guid organizationId,
    Guid serviceRequestId,
    Guid assignmentId,
    CancellationToken cancellationToken = default)
    {
        var serviceRequest = await context.ServiceRequests
            .FirstOrDefaultAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (serviceRequest is null)
            return Result<bool>.NotFound(
                "Servis talebi bulunamadı.");

        if (serviceRequest.Status != ServiceRequestStatus.Assigned)
            return Result<bool>.Conflict(
                "Yalnızca atanmış durumdaki servis taleplerinde atama kaldırılabilir.");

        var assignment = await context.ServiceAssignments
            .Include(x => x.TechnicianProfile)
            .FirstOrDefaultAsync(
                x => x.Id == assignmentId &&
                     x.ServiceRequestId == serviceRequestId &&
                     x.UnassignedAt == null,
                cancellationToken);

        if (assignment is null)
            return Result<bool>.NotFound(
                "Aktif teknisyen ataması bulunamadı.");

        var now = DateTimeOffset.Now;

        // Devam eden bir randevu varsa atama kaldırılamaz.
        var hasOngoingAppointment = await context.Appointments
            .AnyAsync(
                x => x.ServiceAssignmentId == assignmentId &&
                     (x.Status == AppointmentStatus.Scheduled ||
                      x.Status == AppointmentStatus.Confirmed) &&
                     x.StartsAt <= now &&
                     x.EndsAt > now,
                cancellationToken);

        if (hasOngoingAppointment)
            return Result<bool>.Conflict(
                "Devam eden bir randevu varken teknisyen ataması kaldırılamaz.");

        // Gelecekteki aktif randevuları iptal et.
        var upcomingAppointments = await context.Appointments
            .Where(x =>
                x.ServiceAssignmentId == assignmentId &&
                (x.Status == AppointmentStatus.Scheduled ||
                 x.Status == AppointmentStatus.Confirmed) &&
                x.StartsAt > now)
            .ToListAsync(cancellationToken);

        foreach (var appointment in upcomingAppointments)
        {
            appointment.Status = AppointmentStatus.Cancelled;
        }

        // Atamayı silmek yerine kaldırılma tarihini kaydet.
        assignment.UnassignedAt = now;

        // Teknisyenin başka aktif ataması var mı?
        var hasOtherActiveAssignments = await context.ServiceAssignments
            .AnyAsync(
                x => x.TechnicianProfileId == assignment.TechnicianProfileId &&
                     x.Id != assignment.Id &&
                     x.UnassignedAt == null,
                cancellationToken);

        assignment.TechnicianProfile.IsAvailable =
            !hasOtherActiveAssignments;

        // Servis talebini tekrar beklemeye al.
        var previousStatus = serviceRequest.Status;

        serviceRequest.Status = ServiceRequestStatus.Pending;

        var statusHistory = new ServiceStatusHistory
        {
            ServiceRequestId = serviceRequest.Id,
            PreviousStatus = previousStatus,
            NewStatus = ServiceRequestStatus.Pending,
            Note = "Teknisyen ataması kaldırıldı."
        };

        await context.ServiceStatusHistories.AddAsync(
            statusHistory, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private static ResultServiceAssignmentDto MapToDto(
        ServiceAssignment assignment,
        string requestNumber,
        TechnicianProfile technician)
    {
        return new ResultServiceAssignmentDto(
            assignment.Id,
            assignment.ServiceRequestId,
            requestNumber,
            technician.Id,
            $"{technician.AppUser.FirstName} {technician.AppUser.LastName}",
            technician.EmployeeNumber,
            technician.Specialization,
            assignment.Notes,
            assignment.CreatedAt,
            assignment.UnassignedAt);
    }
}