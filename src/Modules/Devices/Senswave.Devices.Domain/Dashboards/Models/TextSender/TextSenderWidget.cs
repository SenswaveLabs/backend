using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.TextSender;

public class TextSenderWidget
{
    [JsonPropertyName("defaultPayload")]
    public string DefaultPayload { get; set; } = string.Empty;
}