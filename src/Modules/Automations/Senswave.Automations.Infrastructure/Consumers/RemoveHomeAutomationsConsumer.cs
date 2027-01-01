using Senswave.Automations.Domain.Repositories;
using Senswave.Integration.Automations.RemoveHomeAutomations;
using Senswave.Integration.Shared;

namespace Senswave.Automations.Infrastructure.Consumers;

internal sealed class RemoveHomeAutomationsConsumer(
    ICommandAutomationRepository repository,
    ILogger<RemoveHomeAutomationsConsumer> logger) : IConsumer<RemoveHomeAutomationsRequest>
{
    public async Task Consume(ConsumeContext<RemoveHomeAutomationsRequest> context)
    {
        var homeId = context.Message.HomeId;
        var result = await repository.DeleteHomeReferences(homeId, context.CancellationToken);

        if (result.IsFailure)
        {
            await context.RespondAsync<RemoveHomeAutomationsResponse>(BaseInternalResponse.Failure(result.Errors[0]));
            return;
        }

        logger.LogInformation("[HomeId: {HomeId}] Deleted automations of the home.", homeId);

        await context.RespondAsync<RemoveHomeAutomationsResponse>(BaseInternalResponse.Success());
    }
}
