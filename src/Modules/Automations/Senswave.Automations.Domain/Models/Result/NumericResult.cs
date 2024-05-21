namespace Senswave.Automations.Domain.Models;

public class NumericResult
{
    public Guid OperationId { get; set; }
    public bool SendAsString { get; set; }
    public double Value { get; set; }
}
