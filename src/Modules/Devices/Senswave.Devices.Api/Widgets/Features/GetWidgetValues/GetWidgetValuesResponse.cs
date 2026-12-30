using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.GetWidgetValues;

public class GetWidgetValuesResponse
{
    public DateTime? FromUtc { get; set; }

    public DateTime? ToUtc { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public List<WidgetValueDto> Items { get; set; } = [];
}

public class WidgetValueDto
{
    public DateTime ProcessedAtUtc { get; set; }

    public JsonNode? Value { get; set; }
}
