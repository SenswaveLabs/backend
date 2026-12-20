using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Options;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Runs;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class CommandAutomationRepository(
    AutomationsContext context,
    ILogger<CommandAutomationRepository> logger) : ICommandAutomationRepository
{
    public async Task<Automation?> GetAutomation(Guid automationId, CancellationToken cancellationToken) => await context.Automations
        .Where(x => x.Id == automationId)
        .Include(x => x.Conditions)
        .Include(x => x.Results)
        .Include(x => x.Triggers)
        .Include(x => x.HomesReference)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Automation?> GetAutomationToDelete(Guid automationId, CancellationToken cancellationToken)
     => await context.Automations
        .Where(x => x.Id == automationId)
        .Include(x => x.HomesReference)
        .ThenInclude(x => x.Automations)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Result> UpdateAutomation(Automation automation, CancellationToken cancellationToken)
    {
        // Replaced conditions, results and triggers are new entities whose ids are already set.
        // Change detection would find them through the tracked automation and mark them Modified,
        // so EF would update rows that do not exist. They are marked Added with detection off.
        var autoDetectChanges = context.ChangeTracker.AutoDetectChangesEnabled;
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        try
        {
            MarkNewAsAdded(automation.Conditions);
            MarkNewAsAdded(automation.Results);
            MarkNewAsAdded(automation.Triggers);
        }
        finally
        {
            context.ChangeTracker.AutoDetectChangesEnabled = autoDetectChanges;
        }

        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!await context.LockAutomation(automation.Id, cancellationToken))
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.NotFound("AutomationNotFound", "Automation was not found."));
            }

            context.Automations.Update(automation);

            // Run state is changed only by atomic updates; an edit must not overwrite it with old values.
            var entry = context.Entry(automation);
            entry.Property(x => x.LastTriggeredAtUtc).IsModified = false;
            entry.Property(x => x.RunsDayUtc).IsModified = false;
            entry.Property(x => x.RunsToday).IsModified = false;

            // The last value is changed only by runs; an edit must not overwrite it with an old value.
            foreach (var trigger in automation.Triggers.Where(x => context.Entry(x).State == EntityState.Modified))
                context.Entry(trigger).Property(x => x.LastValue).IsModified = false;

            // An edit never changes the home. Writing it would lock the home row that runs update.
            var homeEntry = context.Entry(automation.HomesReference);
            if (homeEntry.State == EntityState.Modified)
                homeEntry.State = EntityState.Unchanged;

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Automation: {automationId}] Failed to update automation.", automation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    private void MarkNewAsAdded<T>(IEnumerable<T> children) where T : class
    {
        foreach (var child in children)
        {
            var entry = context.Entry(child);
            if (entry.State == EntityState.Detached)
                entry.State = EntityState.Added;
        }
    }

    public async Task<Result> CreateAutomation(Automation automation, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await context.Automations.AddAsync(automation, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Automation: {automationId}] Failed to create automation.", automation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteAutomation(Automation automation, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            context.Automations.Remove(automation);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[Automation: {automationId}] Failed to delete automation.", automation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<TriggerRunOutcome> TryRunTrigger(
        Guid triggerId,
        Guid automationId,
        Guid homeReferenceId,
        string? value,
        Func<CancellationToken, Task<bool>> conditionsMet,
        DateTime nowUtc,
        LimitsOptions limits,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(nowUtc);
        var cooldownEnd = nowUtc.AddSeconds(-limits.TriggerCooldownSeconds);

        // On an exception the transaction is disposed without a commit, so nothing is saved.
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        if (!await context.LockAutomation(automationId, cancellationToken))
        {
            await transaction.CommitAsync(cancellationToken);
            return TriggerRunOutcome.NotChanged;
        }

        // EF compensates for nulls, so this compares like IS DISTINCT FROM. The row lock it takes
        // makes a second message with the same value wait and then see no change.
        var valueChanged = await context.AutomationTriggers
            .Where(x => x.Id == triggerId && x.LastValue != value)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastValue, value), cancellationToken);

        if (valueChanged == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            return TriggerRunOutcome.NotChanged;
        }

        if (!await conditionsMet(cancellationToken))
        {
            await transaction.CommitAsync(cancellationToken);
            return TriggerRunOutcome.ConditionsNotMet;
        }

        // A blocked run rolls back only the counters; the new value is still saved.
        const string countersSavepoint = "run_counters";
        await transaction.CreateSavepointAsync(countersSavepoint, cancellationToken);

        var automationUpdated = await context.Automations
            .Where(x => x.Id == automationId
                && (x.LastTriggeredAtUtc == null || x.LastTriggeredAtUtc <= cooldownEnd)
                && (x.RunsDayUtc != today || x.RunsToday < limits.RunsPerAutomationPerDay))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RunsToday, x => x.RunsDayUtc == today ? x.RunsToday + 1 : 1)
                .SetProperty(x => x.RunsDayUtc, today)
                .SetProperty(x => x.LastTriggeredAtUtc, nowUtc), cancellationToken);

        if (automationUpdated == 0)
        {
            var automation = await context.Automations.AsNoTracking()
                .Where(x => x.Id == automationId)
                .Select(x => new { x.LastTriggeredAtUtc, x.RunsDayUtc, x.RunsToday })
                .FirstAsync(cancellationToken);

            await transaction.RollbackToSavepointAsync(countersSavepoint, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return NotAllowed(AutomationRunRules.CheckAutomation(
                automation.LastTriggeredAtUtc, automation.RunsDayUtc, automation.RunsToday, nowUtc, limits));
        }

        var homeUpdated = await context.HomeReferences
            .Where(x => x.Id == homeReferenceId
                && (x.RunsDayUtc != today || x.RunsToday < limits.RunsPerHomePerDay))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RunsToday, x => x.RunsDayUtc == today ? x.RunsToday + 1 : 1)
                .SetProperty(x => x.RunsDayUtc, today), cancellationToken);

        if (homeUpdated == 0)
        {
            await transaction.RollbackToSavepointAsync(countersSavepoint, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return TriggerRunOutcome.HomeDailyLimit;
        }

        await transaction.CommitAsync(cancellationToken);
        return TriggerRunOutcome.Allowed;
    }

    // The row was changed by another message between the update and this read.
    private static TriggerRunOutcome NotAllowed(TriggerRunOutcome outcome) =>
        outcome == TriggerRunOutcome.Allowed ? TriggerRunOutcome.Cooldown : outcome;

    public async Task<HomeReference?> GetHomeReference(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        return await context.HomeReferences
            .Where(x => x.HomeId == homeId && x.OwnerId == userId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Result> CreateHomeReference(HomeReference homeReference, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await context.HomeReferences.AddAsync(homeReference, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[HomeReference] Failed to create home reference for Home: {homeId}, Owner: {ownerId}",
                homeReference.HomeId, homeReference.OwnerId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteHomeReference(HomeReference homeReference, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            context.HomeReferences.Remove(homeReference);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[HomeReference] Failed to delete home reference for Home: {homeId}, Owner: {ownerId}",
                homeReference.HomeId, homeReference.OwnerId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }
}
