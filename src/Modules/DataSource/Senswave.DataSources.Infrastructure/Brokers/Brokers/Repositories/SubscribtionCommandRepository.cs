using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Repositories;

internal sealed class SubscribtionCommandRepository(
    DataSourcesContext context,
    ILogger<SubscribtionCommandRepository> logger) : ISubscribtionCommandRepository
{
    public async Task<Result> CreateSubscribtion(Guid brokerId, string topic, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscribtion = new Subscribtion
            {
                BrokerId = brokerId,
                Topic = topic
            };

            await context.Subscribtions.AddAsync(subscribtion, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrokerId: {BrokerId}] [Topic: {Topic}] Failed to create subscription for broker.", brokerId, topic);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public Task<Subscribtion?> GetSubscriptionWithBroker(Guid subscriptionId, CancellationToken cancellationToken) => context.Subscribtions
        .Include(s => s.Broker)
        .FirstOrDefaultAsync(x => x.Id == subscriptionId, cancellationToken);

    public Task<Subscribtion?> GetSubscriptionByTopic(Guid brokerId, string topic, CancellationToken cancellationToken) => context.Subscribtions
        .Include(s => s.Broker)
        .Where(s => s.Broker.Id == brokerId)
        .Where(s => s.Topic == topic)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<Result> DeleteSubscribtion(Guid subscriptionId, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscribtion = await context.Subscribtions
                .FirstOrDefaultAsync(x => x.Id == subscriptionId, cancellationToken);

            if (subscribtion is null)
                return Result.Failure(Error.NotFound("SubscribtionNotFound", "The subscription was not found."));

            context.Subscribtions.Remove(subscribtion);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[SubscriptionId: {SubscriptionId}] Failed to delete subscription.", subscriptionId);
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }

    public async Task<Result<List<Subscribtion>>> DeleteAllSubscribtions(Guid dataSourceId, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscribtions = await context.Subscribtions.Where(x => x.BrokerId == dataSourceId).ToListAsync(cancellationToken);
            context.Subscribtions.RemoveRange(subscribtions);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<List<Subscribtion>>.Success(subscribtions);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[BrokerId: {BrokerId}] Failed to remove all subscriptions of broker.", dataSourceId);
            await transaction.RollbackAsync(cancellationToken);
            return Result<List<Subscribtion>>.Failure(Error.ServerError("TransactionFailed", "Unexpected error occurred. Please try again."));
        }
    }
}
