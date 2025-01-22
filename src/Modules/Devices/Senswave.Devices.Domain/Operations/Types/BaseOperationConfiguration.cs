using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Types;

public class BaseOperationConfiguration
{
    [JsonPropertyName("isJson")]
    public bool IsJson { get; set; }

    [JsonPropertyName("jsonNames")]
    public string[] JsonNames { get; set; } = [];
}
