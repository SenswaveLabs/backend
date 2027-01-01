using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Services;
using Senswave.Integration.Automations.TriggerOperationEvent;

namespace Senswave.Devices.Infrastructure.Consumers;

public class ExternalDeviceActionConsumer(
    ILogger<ExternalDeviceActionConsumer> logger,
    IActionService actionService)
    : IConsumer<ExternalDeviceActionRequest>
{
    public async Task Consume(ConsumeContext<ExternalDeviceActionRequest> context)
    {
        var actions = context.Message.OperationsWithValues
            .Select(x => new ExternalActionModel { OperationId = x.OperationId, Value = x.Value })
            .ToList();

        logger.LogInformation("[OperationIds: {OperationIds}] Assembling operations with automation.",
            string.Join(", ", actions.Select(action => action.OperationId)));

        await actionService.ExternalActions(actions, context.CancellationToken);
    }
}
