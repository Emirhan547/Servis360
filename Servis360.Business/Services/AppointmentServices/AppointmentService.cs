using Servis360.Business.Dtos.AppointmentDtos;
using Servis360.Business.Results;

namespace Servis360.Business.Services.AppointmentServices;

public interface IAppointmentService
{
    Task<Result<ResultAppointmentDto>> CreateAsync(Guid organizationId,Guid serviceRequestId,CreateAppointmentDto dto,CancellationToken cancellationToken = default);
    Task<Result<List<ResultAppointmentDto>>> GetByServiceRequestAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default);
    Task<Result<ResultAppointmentDto>> GetByIdAsync(Guid organizationId,Guid serviceRequestId,Guid appointmentId,CancellationToken cancellationToken = default);
    Task<Result<ResultAppointmentDto>> RescheduleAsync(Guid organizationId,Guid serviceRequestId,Guid appointmentId,RescheduleAppointmentDto dto,CancellationToken cancellationToken = default);

    Task<Result<ResultAppointmentDto>> ChangeStatusAsync(Guid organizationId,Guid serviceRequestId,Guid appointmentId,ChangeAppointmentStatusDto dto,CancellationToken cancellationToken = default);
}