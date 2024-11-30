namespace Senswave.Automations.Api.Features.PostAutomation;

public class PostConditionItemDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    
    // Can be Boolean, Numeric or Texr
    public string ConditionType { get; set; } = string.Empty;

    public string ConditionConfiguration { get; set; }= string.Empty;
}