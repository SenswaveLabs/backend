namespace Senswave.Automations.Application.Models;

public class AutomationListModel
{
    public IList<AutomationModel> Items { get; set; } = [];

    public HomeRunLimitsModel HomeRunLimits { get; set; } = new();
}
