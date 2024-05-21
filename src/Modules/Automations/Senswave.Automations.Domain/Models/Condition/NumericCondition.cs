namespace Senswave.Automations.Domain.Models;

public class NumericCondition
{
    public Guid OperationId { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
}
