using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Dashboards.Models.RadioButton;

public class RadioButtonWidget
{
    [JsonPropertyName("options")]
    public IList<RadioButtonOption> Options { get; set; } = [];
}