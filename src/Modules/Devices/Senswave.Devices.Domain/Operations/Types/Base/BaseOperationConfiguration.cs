namespace Senswave.Devices.Domain.Operations.Types.Base;

public class BaseOperationConfiguration : IOperationConfiguration
{
    [JsonPropertyName("isJson")]
    public bool IsJson { get; set; }

    [JsonPropertyName("jsonNames")]
    public string[] JsonNames { get; set; } = [];

    [JsonPropertyName("SaveOnlyOnIncomingOperationAction")]
    public bool SaveOnlyOnIncomingOperationAction { get; set; } = true;


    [JsonIgnore]
    public bool IsNotJson => !IsJson;
}
