using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.DeleteAllSubscribtions;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

internal sealed class DeleteAllSubscribtionsConsumer(
    ISubscribtionCommandRepository repository) : IConsumer<DeleteAllSubscribtionsRequest>
{
    public  async Task Consume(ConsumeContext<DeleteAllSubscribtionsRequest> context)
    {
        var removeResult = await repository.DeleteAllSubscribtions(context.Message.DataSourceId, context.CancellationToken);

        var response = BaseInternalResponse.Success();

        if (removeResult.IsFailure)
        {
            response = BaseInternalResponse.Failure(removeResult.Errors[0]);
        }

        await context.RespondAsync<DeleteAllSubscribtionsResponse>(response);
    }
}
