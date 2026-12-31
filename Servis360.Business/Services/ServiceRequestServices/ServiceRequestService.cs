using Microsoft.EntityFrameworkCore;
using Servis360.Business.Dtos.ServiceRequestDtos;
using Servis360.Business.Results;
using Servis360.DataAccess.Context;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Enums;

namespace Servis360.Business.Services.ServiceRequestServices;

public sealed class ServiceRequestService(AppDbContext context): IServiceRequestService
{
    public async Task<Result<ResultServiceRequestDto>> CreateAsync(Guid organizationId,CreateServiceRequestDto dto,CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations.AnyAsync(x => x.Id == organizationId && x.IsActive,cancellationToken);

        if (!organizationExists)
            return Result<ResultServiceRequestDto>.NotFound("Organizasyon bulunamadı veya pasif durumda.");

        var customer = await context.Customers.FirstOrDefaultAsync(x => x.Id == dto.CustomerId &&x.OrganizationId == organizationId &&x.IsActive,cancellationToken);

        if (customer is null)
            return Result<ResultServiceRequestDto>.NotFound("Müşteri bulunamadı veya pasif durumda.");

        var category = await context.ServiceCategories.FirstOrDefaultAsync(x => x.Id == dto.ServiceCategoryId &&x.OrganizationId == organizationId &&x.IsActive,cancellationToken);

        if (category is null)
            return Result<ResultServiceRequestDto>.NotFound("Hizmet kategorisi bulunamadı veya pasif durumda.");

        var serviceRequest = new ServiceRequest
        {
            OrganizationId = organizationId,
            CustomerId = customer.Id,
            ServiceCategoryId = category.Id,
            RequestNumber = GenerateRequestNumber(),
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = ServiceRequestStatus.Pending,
            ServiceAddress = dto.ServiceAddress,
            City = dto.City,
            District = dto.District
        };

        var statusHistory = new ServiceStatusHistory
        {
            ServiceRequestId = serviceRequest.Id,
            PreviousStatus = null,
            NewStatus = ServiceRequestStatus.Pending,
            Note = "Servis talebi oluşturuldu."
        };

        await context.ServiceRequests.AddAsync(serviceRequest, cancellationToken);
        await context.ServiceStatusHistories.AddAsync(statusHistory, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result<ResultServiceRequestDto>.Success(MapToDto(serviceRequest, customer.Name, category.Name));
    }

    public async Task<Result<List<ResultServiceRequestDto>>> GetAllAsync(Guid organizationId,CancellationToken cancellationToken = default)
    {
        var organizationExists = await context.Organizations.AnyAsync(x => x.Id == organizationId, cancellationToken);
        if (!organizationExists)
            return Result<List<ResultServiceRequestDto>>.NotFound("Organizasyon bulunamadı.");
        var serviceRequests = await ProjectToDto(context.ServiceRequests.AsNoTracking().Where(x => x.OrganizationId == organizationId).OrderByDescending(x => x.CreatedAt)).ToListAsync(cancellationToken);

        return Result<List<ResultServiceRequestDto>>.Success(serviceRequests);
    }

    public async Task<Result<ResultServiceRequestDto>> GetByIdAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default)
    {
        var serviceRequest = await ProjectToDto(context.ServiceRequests.AsNoTracking().Where(x =>x.OrganizationId == organizationId &&x.Id == serviceRequestId)).FirstOrDefaultAsync(cancellationToken);

        if (serviceRequest is null)
            return Result<ResultServiceRequestDto>.NotFound("Servis talebi bulunamadı.");

        return Result<ResultServiceRequestDto>.Success(serviceRequest);
    }

    public async Task<Result<ResultServiceRequestDto>> UpdateAsync(Guid organizationId,Guid serviceRequestId,UpdateServiceRequestDto dto,CancellationToken cancellationToken = default)
    {
        var serviceRequest = await context.ServiceRequests.FirstOrDefaultAsync(x => x.Id == serviceRequestId &&x.OrganizationId == organizationId,cancellationToken);

        if (serviceRequest is null)
            return Result<ResultServiceRequestDto>.NotFound("Servis talebi bulunamadı.");

        var category = await context.ServiceCategories.FirstOrDefaultAsync(x => x.Id == dto.ServiceCategoryId &&x.OrganizationId == organizationId &&x.IsActive,cancellationToken);

        if (category is null)
            return Result<ResultServiceRequestDto>.NotFound("Hizmet kategorisi bulunamadı veya pasif durumda.");
        serviceRequest.Title = dto.Title;
        serviceRequest.Description = dto.Description;
        serviceRequest.Priority = dto.Priority;
        serviceRequest.ServiceAddress = dto.ServiceAddress;
        serviceRequest.City = dto.City;
        serviceRequest.District = dto.District;
        serviceRequest.ServiceCategoryId = category.Id;

        await context.SaveChangesAsync(cancellationToken);

        var updatedServiceRequest = await ProjectToDto(context.ServiceRequests.AsNoTracking().Where(x => x.Id == serviceRequestId &&x.OrganizationId == organizationId)).FirstAsync(cancellationToken);

        return Result<ResultServiceRequestDto>.Success(updatedServiceRequest);
    }

    public async Task<Result<bool>> DeleteAsync(Guid organizationId,Guid serviceRequestId,CancellationToken cancellationToken = default)
    {
        var serviceRequest = await context.ServiceRequests.FirstOrDefaultAsync(x => x.Id == serviceRequestId && x.OrganizationId == organizationId,cancellationToken);
        if (serviceRequest is null)
            return Result<bool>.NotFound("Servis talebi bulunamadı.");
        context.ServiceRequests.Remove(serviceRequest);
        await context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    private static string GenerateRequestNumber()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

        return $"SR-{DateTimeOffset.Now:yyyyMMdd}-{suffix}";
    }

    private static ResultServiceRequestDto MapToDto(ServiceRequest serviceRequest,string customerName,string categoryName)
    {
        return new ResultServiceRequestDto(serviceRequest.Id,
            serviceRequest.RequestNumber,
            serviceRequest.Title,
            serviceRequest.Description,
            serviceRequest.Priority,
            serviceRequest.Status,
            serviceRequest.ServiceAddress,
            serviceRequest.City,
            serviceRequest.District,
            serviceRequest.CustomerId,
            customerName,
            serviceRequest.ServiceCategoryId,
            categoryName,
            serviceRequest.CreatedAt);
    }

    private static IQueryable<ResultServiceRequestDto> ProjectToDto(IQueryable<ServiceRequest> query)
    {
        return query.Select(x => new ResultServiceRequestDto(
            x.Id,
            x.RequestNumber,
            x.Title,
            x.Description,
            x.Priority,
            x.Status,
            x.ServiceAddress,
            x.City,
            x.District,
            x.CustomerId,
            x.Customer.Name,
            x.ServiceCategoryId,
            x.ServiceCategory.Name,
            x.CreatedAt));
    }
    public async Task<Result<ResultServiceRequestDto>> ChangeStatusAsync(
    Guid organizationId,
    Guid serviceRequestId,
    ChangeServiceRequestStatusDto dto,
    CancellationToken cancellationToken = default)
    {
        var serviceRequest = await context.ServiceRequests
            .FirstOrDefaultAsync(
                x => x.Id == serviceRequestId &&
                     x.OrganizationId == organizationId,
                cancellationToken);

        if (serviceRequest is null)
            return Result<ResultServiceRequestDto>.NotFound(
                "Servis talebi bulunamadı.");

        var previousStatus = serviceRequest.Status;

        if (previousStatus == dto.NewStatus)
            return Result<ResultServiceRequestDto>.Conflict(
                "Servis talebi zaten bu durumda.");

        if (!CanTransition(previousStatus, dto.NewStatus))
            return Result<ResultServiceRequestDto>.Conflict(
                $"{previousStatus} durumundan {dto.NewStatus} durumuna geçiş yapılamaz.");

        serviceRequest.Status = dto.NewStatus;

        var statusHistory = new ServiceStatusHistory
        {
            ServiceRequestId = serviceRequest.Id,
            PreviousStatus = previousStatus,
            NewStatus = dto.NewStatus,
            Note = dto.Note
        };

        await context.ServiceStatusHistories.AddAsync(
            statusHistory, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        var updatedServiceRequest = await ProjectToDto(
                context.ServiceRequests
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == serviceRequestId &&
                        x.OrganizationId == organizationId))
            .FirstAsync(cancellationToken);

        return Result<ResultServiceRequestDto>.Success(
            updatedServiceRequest);
    }
    private static bool CanTransition(
    ServiceRequestStatus currentStatus,
    ServiceRequestStatus newStatus)
    {
        return currentStatus switch
        {
            ServiceRequestStatus.Pending =>
                newStatus is ServiceRequestStatus.Assigned
                    or ServiceRequestStatus.Cancelled,

            ServiceRequestStatus.Assigned =>
                newStatus is ServiceRequestStatus.InProgress
                    or ServiceRequestStatus.Cancelled,

            ServiceRequestStatus.InProgress =>
                newStatus is ServiceRequestStatus.WaitingForCustomer
                    or ServiceRequestStatus.WaitingForParts
                    or ServiceRequestStatus.Completed
                    or ServiceRequestStatus.Cancelled,

            ServiceRequestStatus.WaitingForCustomer =>
                newStatus is ServiceRequestStatus.InProgress
                    or ServiceRequestStatus.Cancelled,

            ServiceRequestStatus.WaitingForParts =>
                newStatus is ServiceRequestStatus.InProgress
                    or ServiceRequestStatus.Cancelled,

            _ => false
        };
    }

}