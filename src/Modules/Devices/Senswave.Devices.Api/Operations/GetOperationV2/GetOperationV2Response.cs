using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Operations.GetOperationV2;

public class GetOperationV2Response
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public JsonObject Configuration { get; set; } = [];

    public Guid? DataPointId { get; set; }
}
