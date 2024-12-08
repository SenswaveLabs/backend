using MassTransit;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.LastOperationValue;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

public class LastOperationValueConsumer(
    IOperationQueryRepository queryRepository)
    : IConsumer<LastOperationValueRequest>
{
    public async Task Consume(ConsumeContext<LastOperationValueRequest> context)
    {
        var operation = await queryRepository.GetOperation(context.Message.OperationId, context.CancellationToken);

        if (operation is null || operation.OperationValues.Count == 0)
        {
            await context.RespondAsync(ErrorResponse());
            return;
        }

        var response = new LastOperationValueResponse
        {
            LastValue = operation!.OperationValues.Last().Value
        };
        
        await context.RespondAsync(response);
    }

    private LastOperationValueResponse ErrorResponse()
        => new LastOperationValueResponse { StatusCode = InternalRequestStatus.Failure };
}