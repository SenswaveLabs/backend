
using Senswave.Abstractions.Commands;

namespace Senswave.Automations.Application.Features.EnableAutomation;

public class EnableAutomationCommand: ICommand
{
    public Guid AutomationId { get; set; } = Guid.Empty;

    public Guid UserId { get; set; } = Guid.Empty;

    public bool? IsEnabled { get; set; } = null;
}