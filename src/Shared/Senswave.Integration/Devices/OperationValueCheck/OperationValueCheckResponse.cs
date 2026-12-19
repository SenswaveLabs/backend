using Senswave.Integration.Shared;

namespace Senswave.Integration.Devices.OperationValueCheck;

public record OperationValueCheckResponse : BaseInternalResponse
{
    public string OperationType { get; set; } = string.Empty;

    public bool AreValuesValid { get; set; }
}
