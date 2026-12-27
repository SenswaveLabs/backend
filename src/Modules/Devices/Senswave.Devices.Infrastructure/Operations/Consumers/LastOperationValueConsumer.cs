using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.LastOperationValue;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class LastOperationValueConsumer(
    IOperationQueryRepository queryRepository,
    ILogger<LastOperationValueConsumer> logger) : IConsumer<LastOperationValueRequest>
{
    public async Task Consume(ConsumeContext<LastOperationValueRequest> context)
    {
        var operation = await queryRepository.GetOperation(context.Message.OperationId, context.CancellationToken);

        if (operation is null || operation.Values.Count == 0)
        {
            logger.LogWarning(
                "[OperationId: {OperationId}] Last operation value request failed. Operation not found or has no values.",
                context.Message.OperationId);
            await context.RespondAsync(ErrorResponse());
            return;
        }

        var response = new LastOperationValueResponse
        {
            HomeId = operation.Device?.HomeReference.HomeId ?? Guid.Empty,

            // The values come from the database in no guaranteed order, so the newest is chosen by time.
            LastValue = operation.Values.MaxBy(value => value.ProcessedAtUtc)!.Value
        };

        logger.LogInformation(
            "[OperationId: {OperationId}] Last operation value request processed successfully. Last value: {LastValue}",
            context.Message.OperationId, response.LastValue);
        await context.RespondAsync(response);
    }

    private static LastOperationValueResponse ErrorResponse() => new()
    {
        StatusCode = InternalRequestStatus.Failure
    };
}
