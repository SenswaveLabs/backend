using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.LastOperationValues;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class LastOperationValuesConsumer(
    IOperationQueryRepository queryRepository,
    ILogger<LastOperationValuesConsumer> logger) : IConsumer<LastOperationValuesRequest>
{
    public async Task Consume(ConsumeContext<LastOperationValuesRequest> context)
    {
        var lastValues = await queryRepository.GetLastValues(context.Message.OperationIds, context.CancellationToken);

        logger.LogDebug("[Count: {Count}] Last operation values request processed successfully.", lastValues.Count);

        await context.RespondAsync(new LastOperationValuesResponse
        {
            LastValues = lastValues.ToDictionary(value => value.OperationId, value => value.Value)
        });
    }
}
