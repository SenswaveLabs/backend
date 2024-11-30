namespace Senswave.Automations.Application.Features.GetAutomations.AutomationDto;

public class ResultDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ValueToSend { get; set; } = string.Empty;
}