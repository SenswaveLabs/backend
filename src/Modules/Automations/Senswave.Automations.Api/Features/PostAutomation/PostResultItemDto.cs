namespace Senswave.Automations.Api.Features.PostAutomation;

public class PostResultItemDto
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public string ValueToSend { get; set; } = string.Empty;
}