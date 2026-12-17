using Senswave.Integration.Automations.Events;

namespace Senswave.LiveUpdates.Api.Services.AutomationsUpdates;

public interface IAutomationsUpdateService
{
    Task UpdateAutomationRequiresReview(AutomationRequiresReviewEvent update, CancellationToken cancellationToken);
}
