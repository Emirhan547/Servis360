using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Common;
using System.Security.Claims;

namespace Servis360.DataAccess.Interceptors;

public sealed class AuditingSaveChangesInterceptor(
    IHttpContextAccessor httpContextAccessor) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null)
            return;

        var currentUserId = GetCurrentUserId();
        var now = DateTimeOffset.Now;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                switch (entry.Entity)
                {
                    case BaseEntity entity:
                        entity.CreatedAt = now;
                        entity.CreatedByUserId = currentUserId;
                        entity.UpdatedAt = null;
                        entity.UpdatedByUserId = null;
                        break;

                    case AppUser user:
                        user.CreatedAt = now;
                        user.CreatedByUserId = currentUserId;
                        user.UpdatedAt = null;
                        user.UpdatedByUserId = null;
                        break;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                switch (entry.Entity)
                {
                    case BaseEntity entity:
                        entry.Property(nameof(BaseEntity.CreatedAt)).IsModified = false;
                        entry.Property(nameof(BaseEntity.CreatedByUserId)).IsModified = false;

                        entity.UpdatedAt = now;
                        entity.UpdatedByUserId = currentUserId;
                        break;

                    case AppUser user:
                        entry.Property(nameof(AppUser.CreatedAt)).IsModified = false;
                        entry.Property(nameof(AppUser.CreatedByUserId)).IsModified = false;

                        user.UpdatedAt = now;
                        user.UpdatedByUserId = currentUserId;
                        break;
                }
            }
        }
    }

    private Guid? GetCurrentUserId()
    {
        var user = httpContextAccessor.HttpContext?.User;

        var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? user?.FindFirst("sub")?.Value;

        return Guid.TryParse(userId, out var id) ? id : null;
    }
}