namespace Senswave.Devices.Api.Widgets.Features.GetWidgetTypesForOperation;

public class GetWidgetTypesForOperationResponse
{
    public Guid OperationId { get; set; }

    public List<AvailableWidgetTypeDto> Available { get; set; } = [];

    public List<UnavailableWidgetTypeDto> Unavailable { get; set; } = [];
}

public class AvailableWidgetTypeDto
{
    public string Type { get; set; } = string.Empty;
}

public class UnavailableWidgetTypeDto
{
    public string Type { get; set; } = string.Empty;

    public List<WidgetTypeReasonDto> UnavailabilityReasons { get; set; } = [];
}

public class WidgetTypeReasonDto
{
    public string Code { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
