using Microsoft.EntityFrameworkCore;
using Npgsql;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class CommandTriggerRepository(
    AutomationsContext context,
    ILogger<CommandTriggerRepository> logger)
    : ICommandTriggerRepository
{
    private const string UniqueOperationIndex = "UX_AutomationTrigger_Automation_Operation";

    private static Error LastTrigger => Error.Validation("DeleteLastTrigger",
        "User can not delete the last trigger of an automation");

    public async Task<AutomationTrigger?> GetAutomationTrigger(Guid triggerId, CancellationToken cancellationToken)
        => await context.AutomationTriggers
            .Where(trigger => trigger.Id == triggerId)
            .Include(trigger => trigger.Automation)
                .ThenInclude(automation => automation.HomesReference)
            .Include(trigger => trigger.Automation)
                .ThenInclude(automation => automation.Triggers)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Result> AddAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            context.AutomationTriggers.Add(automationTrigger);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: UniqueOperationIndex
        })
        {
            // Another request added a trigger on the same operation after the handler checked it.
            await transaction.RollbackAsync(cancellationToken);
            context.Entry(automationTrigger).State = EntityState.Detached;
            return Result.Failure(Error.Conflict("TriggerAlreadyExists", "The automation already has a trigger on this operation."));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            // Without this a later SaveChanges on the same context would retry the insert.
            context.Entry(automationTrigger).State = EntityState.Detached;
            logger.LogError(ex, "[AutomationTrigger: {triggerId}] Failed to add automation trigger.", automationTrigger.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteAutomationTrigger(AutomationTrigger automationTrigger, CancellationToken cancellationToken)
    {
        var automationId = automationTrigger.Automation.Id;

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // The lock makes concurrent deletes count one after another, so the last trigger stays.
            if (!await context.LockAutomation(automationId, cancellationToken))
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.NotFound("AutomationTriggerNotFound", "Automation was not found."));
            }

            var triggers = await context.AutomationTriggers
                .CountAsync(trigger => trigger.Automation.Id == automationId, cancellationToken);

            if (triggers <= 1)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(LastTrigger);
            }

            context.AutomationTriggers.Remove(automationTrigger);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[AutomationTrigger: {triggerId}] Failed to delete automation trigger.", automationTrigger.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }
}
