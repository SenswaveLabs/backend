using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Widgets.Types.TextSender;

public class TextSenderWidget
{
    [JsonPropertyName("defaultPayload")]
    public string DefaultPayload { get; set; } = string.Empty;
}