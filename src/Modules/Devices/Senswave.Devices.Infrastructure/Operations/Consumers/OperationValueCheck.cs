using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.OperationValueCheck;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationValueCheck(
    ILogger<OperationValueCheck> logger,
    IOperationQueryRepository queryRepository,
    OperationFactory operationFactory)
    : IConsumer<OperationValueCheckRequest>
{
    public async Task Consume(ConsumeContext<OperationValueCheckRequest> context)
    {
        var operationId = context.Message.OperationId;
        var operation = await queryRepository.GetOperation(operationId, context.CancellationToken);

        if (operation is null)
        {
            await context.RespondAsync(new OperationValueCheckResponse { StatusCode = InternalRequestStatus.Failure });
            return;
        }

        var instance = operationFactory.Create(operation);

        if (instance.IsFailure)
        {
            logger.LogError("[OperationId: {OperationId}] Failed to build operation for a value check.", operationId);
            await context.RespondAsync(new OperationValueCheckResponse { StatusCode = InternalRequestStatus.Failure });
            return;
        }

        // CreatePayload only assembles a payload; nothing is published here.
        var areValuesValid = context.Message.Values.All(value => instance.Data.CreatePayload(value).IsSuccess);

        await context.RespondAsync(new OperationValueCheckResponse
        {
            OperationType = operation.Type.ToString(),
            AreValuesValid = areValuesValid
        });
    }
}
