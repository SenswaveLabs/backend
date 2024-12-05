namespace Senswave.Devices.EndTests.Operations.GetOperations;

internal class OperationListResponse
{
    [JsonPropertyName("items")]
    public IList<OperationResponseDto> Operations { get; set; } = [];
}
