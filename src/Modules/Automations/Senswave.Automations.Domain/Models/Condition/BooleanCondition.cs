namespace Senswave.Automations.Domain.Models.Condition;

public class BooleanCondition
{
    public Guid OperationId { get; set; }
    public bool IsOn { get; set; }
}
