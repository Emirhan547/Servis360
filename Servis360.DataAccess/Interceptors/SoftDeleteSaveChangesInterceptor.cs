using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Servis360.Entity.Entities;
using Servis360.Entity.Entities.Common;
using System.Security.Claims;

namespace Servis360.DataAccess.Interceptors;

public sealed class SoftDeleteSaveChangesInterceptor(
    IHttpContextAccessor httpContextAccessor) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplySoftDelete(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplySoftDelete(DbContext? context)
    {
        if (context is null)
            return;

        var currentUserId = GetCurrentUserId();
        var now = DateTimeOffset.Now;

        var deletedEntries = context.ChangeTracker
            .Entries()
            .Where(x => x.State == EntityState.Deleted)
            .ToList();

        foreach (var entry in deletedEntries)
        {
            switch (entry.Entity)
            {
                case BaseEntity entity:
                    if (entity.IsDeleted)
                    {
                        entry.State = EntityState.Unchanged;
                        break;
                    }

                    entry.State = EntityState.Modified;

                    entity.IsDeleted = true;
                    entity.DeletedAt = now;
                    entity.DeletedByUserId = currentUserId;
                    break;

                case AppUser user:
                    if (user.IsDeleted)
                    {
                        entry.State = EntityState.Unchanged;
                        break;
                    }

                    entry.State = EntityState.Modified;

                    user.IsDeleted = true;
                    user.DeletedAt = now;
                    user.DeletedByUserId = currentUserId;
                    break;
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