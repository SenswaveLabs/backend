using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models;

public class JsonOperation
{
    public const string JsonNamesArrayName = "jsonFieldName";

    [JsonPropertyName(JsonNamesArrayName)]
    public string[] JsonNames { get; set; }
}
