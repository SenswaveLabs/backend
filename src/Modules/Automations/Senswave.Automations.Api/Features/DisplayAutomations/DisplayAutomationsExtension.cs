using Senswave.Automations.Application.Models;

namespace Senswave.Automations.Api.Features.DisplayAutomations;

internal static class DisplayAutomationsExtension
{
    public static DisplayAutomationsResponse ToResponse(this AutomationListModel model) => new()
    {
        Items = model.Items,
        HomeRunLimits = model.HomeRunLimits
    };
}
