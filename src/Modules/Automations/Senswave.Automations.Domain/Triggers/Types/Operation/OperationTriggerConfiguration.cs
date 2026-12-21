namespace Senswave.Automations.Domain.Triggers.Types.Operation;

public class OperationTriggerConfiguration
{
    // Stored only in the OperationId column of the trigger, which the unique index and the lookup
    // by operation need. The factory copies it here, so it is not written to the JSON a second time.
    [JsonIgnore]
    public Guid OperationId { get; set; }
}
