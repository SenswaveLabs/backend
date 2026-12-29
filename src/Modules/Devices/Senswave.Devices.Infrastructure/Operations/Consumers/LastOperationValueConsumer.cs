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
        var lastValue = await queryRepository.GetLastValue(context.Message.OperationId, context.CancellationToken);

        if (lastValue.IsFailure)
        {
            logger.LogWarning(
                "[OperationId: {OperationId}] Last operation value request failed, operation not found or has no values.",
                context.Message.OperationId);
            await context.RespondAsync(ErrorResponse());
            return;
        }

        var response = new LastOperationValueResponse
        {
            LastValue = lastValue.Data.Value
        };

        logger.LogInformation(
            "[OperationId: {OperationId}] Last operation value request processed successfully.",
            context.Message.OperationId);
        await context.RespondAsync(response);
    }

    private static LastOperationValueResponse ErrorResponse() => new()
    {
        StatusCode = InternalRequestStatus.Failure
    };
}
