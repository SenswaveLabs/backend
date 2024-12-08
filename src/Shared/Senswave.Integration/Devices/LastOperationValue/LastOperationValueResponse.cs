using Senswave.Integration.Shared;

namespace Senswave.Integration.Devices.LastOperationValue;

public record LastOperationValueResponse: BaseInternalResponse
{
    public string LastValue { get; set; } = string.Empty;
}