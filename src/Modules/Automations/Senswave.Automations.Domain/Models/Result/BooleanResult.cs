namespace Senswave.Automations.Domain.Models;

public class BooleanResult
{
    public Guid OperationId { get; set; }

    public bool SendAsString { get; set; }
    public bool SendOnValue { get; set; }
}
