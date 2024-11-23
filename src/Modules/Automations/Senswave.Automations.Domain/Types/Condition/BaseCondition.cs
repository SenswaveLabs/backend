using System.Text.Json;
using System.Text.Json.Serialization;

namespace Senswave.Automations.Domain.Types.Condition;

public abstract class BaseCondition
{ 
    public Guid OperationId { get; set; } = Guid.Empty;

    public abstract bool Interpret(string operationPayload);
}