using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Senswave.Abstractions.Entities;

namespace Senswave.Infrastructure.Persistence;

/// <summary>
/// Sets <see cref="AuditableEntity.CreatedAtUtc"/> and <see cref="AuditableEntity.UpdatedAtUtc"/>
/// from the <see cref="TimeProvider"/> when changes are saved, so no code reads the system clock for
/// them. A created date that the code set on purpose is kept, and an update never changes it.
/// </summary>
public sealed class AuditTimestampsInterceptor(TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        SetTimestamps(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        SetTimestamps(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void SetTimestamps(DbContext? context)
    {
        if (context is null)
            return;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAtUtc == default)
                        entry.Entity.CreatedAtUtc = now;

                    entry.Entity.UpdatedAtUtc = now;
                    break;

                case EntityState.Modified:
                    entry.Property(x => x.CreatedAtUtc).IsModified = false;
                    entry.Entity.UpdatedAtUtc = now;
                    break;

                default:
                    break;
            }
        }
    }
}
