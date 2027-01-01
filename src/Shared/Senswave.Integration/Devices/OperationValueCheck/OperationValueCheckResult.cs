namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckResult
{
    public bool OperationExists { get; init; }

    public string OperationType { get; init; } = string.Empty;

    public bool AreValuesValid { get; init; }
}
