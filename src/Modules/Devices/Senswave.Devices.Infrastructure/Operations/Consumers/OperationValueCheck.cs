using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.OperationValueCheck;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class OperationValueCheck(
    ILogger<OperationValueCheck> logger,
    IOperationQueryRepository queryRepository,
    OperationFactory operationFactory)
    : IConsumer<OperationValueCheckRequest>
{
    public async Task Consume(ConsumeContext<OperationValueCheckRequest> context)
    {
        var checks = context.Message.Checks;

        var operations = await queryRepository.GetOperationsByIds(
            checks.Select(check => check.OperationId).ToHashSet(), context.CancellationToken);

        var operationsById = operations.ToDictionary(operation => operation.Id);

        await context.RespondAsync(new OperationValueCheckResponse
        {
            Results = [.. checks.Select(check => Check(check, operationsById))]
        });
    }

    private OperationValueCheckResult Check(OperationValueCheckItem check, Dictionary<Guid, Operation> operations)
    {
        if (!operations.TryGetValue(check.OperationId, out var operation))
            return new OperationValueCheckResult();

        var instance = operationFactory.Create(operation);

        if (instance.IsFailure)
        {
            logger.LogError("[OperationId: {OperationId}] Failed to build operation for a value check.", check.OperationId);
            return new OperationValueCheckResult();
        }

        return new OperationValueCheckResult
        {
            OperationExists = true,
            OperationType = operation.Type.ToString(),

            // CreatePayload only assembles a payload; nothing is published here.
            AreValuesValid = check.Values.All(value => instance.Data.CreatePayload(value).IsSuccess)
        };
    }
}
