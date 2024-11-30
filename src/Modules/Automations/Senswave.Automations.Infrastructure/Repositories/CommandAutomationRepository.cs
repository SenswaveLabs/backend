using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;

namespace Senswave.Automations.Infrastructure.Repositories;

internal sealed class CommandAutomationRepository(
    AutomationsContext context)  
    : ICommandAutomationRepository
{
    public async Task SaveAutomation(Automation automation, CancellationToken cancellationToken)
    {
        context.Automations.Update(automation);
        await context.SaveChangesAsync(cancellationToken);
    }
}
