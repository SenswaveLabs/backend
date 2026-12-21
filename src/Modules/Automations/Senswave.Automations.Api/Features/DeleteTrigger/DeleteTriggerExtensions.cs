using Senswave.Automations.Application.Features.DeleteTrigger;

namespace Senswave.Automations.Api.Features.DeleteTrigger;

internal static class DeleteTriggerExtensions
{
    public static DeleteTriggerCommand ToDeleteTriggerCommand(this Guid triggerId, Guid userId) => new()
    {
        TriggerId = triggerId,
        UserId = userId
    };
}
