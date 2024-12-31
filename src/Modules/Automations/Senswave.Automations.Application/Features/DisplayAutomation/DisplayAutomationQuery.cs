using Senswave.Abstractions.Queries;

namespace Senswave.Automations.Application.Features.DisplayAutomation;

public class DisplayAutomationQuery : IQuery<Models.AutomationModel>
{
    public Guid AutomationId { get; set; } = Guid.Empty;

    public Guid UserId { get; set; } = Guid.Empty;
}