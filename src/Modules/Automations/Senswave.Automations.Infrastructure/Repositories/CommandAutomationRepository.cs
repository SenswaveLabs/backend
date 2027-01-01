using Microsoft.EntityFrameworkCore;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;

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
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!await context.LockAutomation(automation.Id, cancellationToken))
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure(Error.NotFound("AutomationNotFound", "Automation was not found."));
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "[AutomationId: {AutomationId}] Failed to update automation.", automation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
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
            logger.LogError(ex, "[AutomationId: {AutomationId}] Failed to create automation.", automation.Id);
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
            logger.LogError(ex, "[AutomationId: {AutomationId}] Failed to delete automation.", automation.Id);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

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
            logger.LogError(ex, "[HomeId: {HomeId}] [OwnerId: {OwnerId}] Failed to create home reference.",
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
            logger.LogError(ex, "[HomeId: {HomeId}] [OwnerId: {OwnerId}] Failed to delete home reference.",
                homeReference.HomeId, homeReference.OwnerId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result> DeleteHomeReferences(Guid homeId, CancellationToken cancellationToken)
    {
        try
        {
            // Automations first: a run locks its automation before the home, and the other order can deadlock.
            await context.Automations
                .Where(x => x.HomesReference.HomeId == homeId)
                .ExecuteDeleteAsync(cancellationToken);

            await context.HomeReferences
                .Where(x => x.HomeId == homeId)
                .ExecuteDeleteAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeId: {HomeId}] Failed to delete home references.", homeId);
            return Result.Failure(Error.ServerError("TransactionError", "Unexpected error occurred. Please try again."));
        }
    }
}
