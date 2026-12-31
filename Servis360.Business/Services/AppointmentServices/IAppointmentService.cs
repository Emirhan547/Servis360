using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.AppointmentDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Services.AppointmentServices;

public sealed class AppointmentService(AppDbContext context): IAppointmentService
{
    public async Task<Result<ResultAppointmentDto>> CreateAsync(Guid organizationId,Guid serviceRequestId,CreateAppointmentDto dto,CancellationToken cancellationToken = default)
    {
        var assignment = await context.ServiceAssignments.Include(x => x.ServiceRequest).ThenInclude(x => x.Organization)
            .Include(x => x.TechnicianProfile).ThenInclude(x => x.AppUser).FirstOrDefaultAsync(
                x => x.ServiceRequestId == serviceRequestId &&x.ServiceRequest.OrganizationId == organizationId &&
                     x.UnassignedAt == null &&!x.TechnicianProfile.IsDeleted,cancellationToken);

        if (assignment is null)
            return Result<ResultAppointmentDto>.NotFound("Servis talebine ait aktif teknisyen ataması bulunamadı.");

        if (!assignment.ServiceRequest.Organization.IsActive)
            return Result<ResultAppointmentDto>.Conflict("Organizasyon aktif durumda değil.");

        if (!assignment.TechnicianProfile.AppUser.IsActive)
            return Result<ResultAppointmentDto>.Conflict("Teknisyenin kullanıcı hesabı aktif değil.");

        if (assignment.ServiceRequest.Status is not (ServiceRequestStatus.Assigned or ServiceRequestStatus.InProgress))
        {
            return Result<ResultAppointmentDto>.Conflict("Bu servis talebi için randevu oluşturulamaz.");
        }

        var hasConflict = await HasAppointmentConflictAsync(assignment.TechnicianProfileId,dto.StartsAt,dto.EndsAt,null,cancellationToken);

        if (hasConflict)
            return Result<ResultAppointmentDto>.Conflict("Teknisyenin belirtilen tarih ve saat aralığında başka bir randevusu bulunuyor.");

        var appointment = new Appointment
        {
            ServiceAssignmentId = assignment.Id,
            StartsAt = dto.StartsAt,
            EndsAt = dto.EndsAt,
            Notes = dto.Notes,
            Status = AppointmentStatus.Scheduled
        };
        await context.Appointments.AddAsync(appointment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        var result = await ProjectToDto(context.Appointments.AsNoTracking().Where(x => x.Id == appointment.Id)).FirstAsync(cancellationToken);
        return Result<ResultAppointmentDto>.Success(result);
    }

    public async Task<Result<List<ResultAppointmentDto>>> GetByServiceRequestAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default)
    {
        var serviceRequestExists = await context.ServiceRequests.AnyAsync(x => x.Id == serviceRequestId &&x.OrganizationId == organizationId,cancellationToken);
        if (!serviceRequestExists)
            return Result<List<ResultAppointmentDto>>.NotFound("Servis talebi bulunamadı.");

        var appointments = await ProjectToDto(context.Appointments.AsNoTracking().Where(x =>x.ServiceAssignment.ServiceRequestId == serviceRequestId &&
                        x.ServiceAssignment.ServiceRequest.OrganizationId == organizationId)
                    .OrderByDescending(x => x.StartsAt)).ToListAsync(cancellationToken);

        return Result<List<ResultAppointmentDto>>.Success(appointments);
    }

    public async Task<Result<ResultAppointmentDto>> GetByIdAsync(Guid organizationId,Guid serviceRequestId,
        Guid appointmentId,
        CancellationToken cancellationToken = default)
    {
        var appointment = await ProjectToDto(
                context.Appointments
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == appointmentId &&
                        x.ServiceAssignment.ServiceRequestId == serviceRequestId &&
                        x.ServiceAssignment.ServiceRequest.OrganizationId == organizationId))
            .FirstOrDefaultAsync(cancellationToken);

        if (appointment is null)
            return Result<ResultAppointmentDto>.NotFound(
                "Randevu bulunamadı.");

        return Result<ResultAppointmentDto>.Success(appointment);
    }

    public async Task<Result<ResultAppointmentDto>> RescheduleAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid appointmentId,
        RescheduleAppointmentDto dto,
        CancellationToken cancellationToken = default)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(
                x => x.Id == appointmentId &&
                     x.ServiceAssignment.ServiceRequestId == serviceRequestId &&
                     x.ServiceAssignment.ServiceRequest.OrganizationId == organizationId &&
                     x.ServiceAssignment.UnassignedAt == null,
                cancellationToken);

        if (appointment is null)
            return Result<ResultAppointmentDto>.NotFound(
                "Aktif atamaya bağlı randevu bulunamadı.");

        if (appointment.Status is not (
            AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
        {
            return Result<ResultAppointmentDto>.Conflict(
                "Yalnızca planlanmış veya onaylanmış randevular yeniden planlanabilir.");
        }

        var technicianProfileId = await context.ServiceAssignments
            .Where(x => x.Id == appointment.ServiceAssignmentId)
            .Select(x => x.TechnicianProfileId)
            .FirstAsync(cancellationToken);

        var hasConflict = await HasAppointmentConflictAsync(
            technicianProfileId,
            dto.StartsAt,
            dto.EndsAt,
            appointmentId,
            cancellationToken);

        if (hasConflict)
            return Result<ResultAppointmentDto>.Conflict(
                "Teknisyenin belirtilen tarih ve saat aralığında başka bir randevusu bulunuyor.");

        appointment.StartsAt = dto.StartsAt;
        appointment.EndsAt = dto.EndsAt;
        appointment.Notes = dto.Notes;

        await context.SaveChangesAsync(cancellationToken);

        var result = await ProjectToDto(
                context.Appointments
                    .AsNoTracking()
                    .Where(x => x.Id == appointmentId))
            .FirstAsync(cancellationToken);

        return Result<ResultAppointmentDto>.Success(result);
    }

    public async Task<Result<ResultAppointmentDto>> ChangeStatusAsync(
        Guid organizationId,
        Guid serviceRequestId,
        Guid appointmentId,
        ChangeAppointmentStatusDto dto,
        CancellationToken cancellationToken = default)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(
                x => x.Id == appointmentId &&
                     x.ServiceAssignment.ServiceRequestId == serviceRequestId &&
                     x.ServiceAssignment.ServiceRequest.OrganizationId == organizationId,
                cancellationToken);

        if (appointment is null)
            return Result<ResultAppointmentDto>.NotFound(
                "Randevu bulunamadı.");

        if (appointment.Status == dto.NewStatus)
            return Result<ResultAppointmentDto>.Conflict(
                "Randevu zaten bu durumda.");

        if (appointment.Status is not (
            AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
        {
            return Result<ResultAppointmentDto>.Conflict(
                "Tamamlanmış, iptal edilmiş veya gerçekleşmemiş randevunun durumu değiştirilemez.");
        }

        if (dto.NewStatus == AppointmentStatus.Completed &&
            appointment.EndsAt > DateTimeOffset.Now)
        {
            return Result<ResultAppointmentDto>.Conflict(
                "Randevu bitiş zamanı gelmeden tamamlanmış olarak işaretlenemez.");
        }

        if (dto.NewStatus == AppointmentStatus.NoShow &&
            appointment.StartsAt > DateTimeOffset.Now)
        {
            return Result<ResultAppointmentDto>.Conflict(
                "Henüz başlamamış bir randevu gerçekleşmedi olarak işaretlenemez.");
        }

        if (!CanTransition(appointment.Status, dto.NewStatus))
            return Result<ResultAppointmentDto>.Conflict(
                "Bu randevu durumu geçişine izin verilmiyor.");

        appointment.Status = dto.NewStatus;

        await context.SaveChangesAsync(cancellationToken);

        var result = await ProjectToDto(
                context.Appointments
                    .AsNoTracking()
                    .Where(x => x.Id == appointmentId))
            .FirstAsync(cancellationToken);

        return Result<ResultAppointmentDto>.Success(result);
    }

    private async Task<bool> HasAppointmentConflictAsync(
        Guid technicianProfileId,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        Guid? excludedAppointmentId,
        CancellationToken cancellationToken)
    {
        return await context.Appointments.AnyAsync(
            x => x.ServiceAssignment.TechnicianProfileId == technicianProfileId &&
                 x.Status != AppointmentStatus.Cancelled &&
                 x.StartsAt < endsAt &&
                 startsAt < x.EndsAt &&
                 (!excludedAppointmentId.HasValue ||
                  x.Id != excludedAppointmentId.Value),
            cancellationToken);
    }

    private static bool CanTransition(
        AppointmentStatus currentStatus,
        AppointmentStatus newStatus)
    {
        return currentStatus switch
        {
            AppointmentStatus.Scheduled =>
                newStatus is AppointmentStatus.Confirmed
                    or AppointmentStatus.Cancelled
                    or AppointmentStatus.NoShow,

            AppointmentStatus.Confirmed =>
                newStatus is AppointmentStatus.Completed
                    or AppointmentStatus.Cancelled
                    or AppointmentStatus.NoShow,

            _ => false
        };
    }

    private static IQueryable<ResultAppointmentDto> ProjectToDto(
        IQueryable<Appointment> query)
    {
        return query.Select(x => new ResultAppointmentDto(
            x.Id,
            x.StartsAt,
            x.EndsAt,
            x.Status,
            x.Notes,
            x.ServiceAssignmentId,
            x.ServiceAssignment.ServiceRequestId,
            x.ServiceAssignment.ServiceRequest.RequestNumber,
            x.ServiceAssignment.TechnicianProfileId,
            x.ServiceAssignment.TechnicianProfile.AppUser.FirstName + " " +
            x.ServiceAssignment.TechnicianProfile.AppUser.LastName,
            x.CreatedAt));
    }
}