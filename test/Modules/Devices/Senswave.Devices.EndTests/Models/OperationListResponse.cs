namespace Senswave.Devices.EndTests.Models;

internal class OperationListResponse
{
    [JsonPropertyName("items")]
    public IList<OperationResponseDto> Operations { get; set; } = [];
}
