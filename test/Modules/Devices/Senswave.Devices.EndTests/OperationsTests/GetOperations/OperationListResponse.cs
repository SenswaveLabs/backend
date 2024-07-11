namespace Senswave.Devices.EndTests.OperationsTests.GetOperations;

internal class OperationListResponse
{
    [JsonPropertyName("items")]
    public IList<OperationResponseDto> Operations { get; set; } = [];
}
