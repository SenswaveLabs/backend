namespace Senswave.Devices.Domain.Operations.Models;

public class ExternalActionModel
{
    public Guid OperationId { get; set; } = Guid.Empty;

    public JsonValue Value { get; set; } = JsonValue.Create(string.Empty);
}
