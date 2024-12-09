using Senswave.Abstractions.Queries;

namespace Senswave.Automations.Application.Features.GetAutomation;

public class GetAutomationQuery: IQuery<AutomationDto.AutomationDto>
{
    public Guid AutomationId { get; set; } = Guid.Empty;

    public Guid UserId { get; set; } = Guid.Empty;
}