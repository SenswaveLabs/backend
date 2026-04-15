namespace Senswave.Devices.Domain.Operations.Types.Base;

public class BaseOperationConfiguration : IOperationConfiguration
{
    [JsonPropertyName("isJson")]
    public bool IsJson { get; set; }

    [JsonIgnore]
    public bool IsNotJson => !IsJson;

    [JsonPropertyName("jsonNames")]
    public string[] JsonNames { get; set; } = [];

    [JsonPropertyName("saveOnlyOnIncomingMessage")]
    public bool SaveOnlyOnIncomingMessage { get; set; } = false;
}
