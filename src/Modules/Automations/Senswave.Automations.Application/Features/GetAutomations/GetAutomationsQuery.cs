using Senswave.Abstractions.Queries;

namespace Senswave.Automations.Application.Features.GetAutomations;

public class GetAutomationsQuery : IQuery<IList<AutomationDto.AutomationDto>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}