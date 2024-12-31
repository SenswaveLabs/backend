namespace Senswave.Automations.Api.Features.CreateAutomation;

public class ResultDto
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public string ValueToSend { get; set; } = string.Empty;
}