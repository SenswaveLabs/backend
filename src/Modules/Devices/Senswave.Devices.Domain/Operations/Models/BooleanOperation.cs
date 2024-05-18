using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Models;

public class BooleanOperation : JsonOperation
{
    public const string FieldOnName = "onValue";
    public const string FieldOffName = "offValue";
    public const string TreatAsString = "treatAsString";

    [JsonPropertyName(FieldOnName)]
    public string OnValue { get; set; }

    [JsonPropertyName(FieldOffName)]
    public string Offalue { get; set; }

    [JsonPropertyName(TreatAsString)]
    public bool ShouldTreatAsString { get; set; }
}
