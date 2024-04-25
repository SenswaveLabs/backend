using Senswave.Devices.Api.Devices.Contracts.GetDevices;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevice;

public class GetDeviceResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("icon")]
    public string Icon { get; set; }
    
    [JsonPropertyName("operation")]
    public OperationDTO? Operation { get; set; }
}