using Senswave.Devices.Domain.Operations.Types.Option.Models;
using Senswave.Devices.Domain.Operations.Types.Base;
using System.Text.Json.Serialization;

namespace Senswave.Devices.Domain.Operations.Types.Option;

public class OptionOperationConfiguration : BaseOperationConfiguration
{
    [JsonPropertyName("options")]
    public List<OptionInfo> Options { get; set; } = [];
}
