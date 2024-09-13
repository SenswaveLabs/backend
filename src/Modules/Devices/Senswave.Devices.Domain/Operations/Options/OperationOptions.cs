namespace Senswave.Devices.Domain.Operations.Options;

public class OperationOptions
{
    public const string SectionName = "Modules:Devices:Operation";

    public OperationValueOptions OperationValue { get; set; } = new();
}
