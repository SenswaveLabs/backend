using Senswave.Automations.Application.Features.GetAutomations.AutomationDto;

namespace Senswave.Automations.Api.Features.GetAutomations;

public class GetAutomationsDto
{
    public IList<AutomationDto> Items { get; set; } = [];
}