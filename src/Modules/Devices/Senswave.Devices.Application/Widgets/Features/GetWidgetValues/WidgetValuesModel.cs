using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

public class WidgetValuesModel
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public List<OperationValue> Values { get; set; } = [];
}
