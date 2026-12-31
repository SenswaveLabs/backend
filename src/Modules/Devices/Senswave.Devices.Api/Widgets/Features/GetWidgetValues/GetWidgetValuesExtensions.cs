using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

namespace Senswave.Devices.Api.Widgets.Features.GetWidgetValues;

internal static class GetWidgetValuesExtensions
{
    public static GetWidgetValuesResponse ToResponse(this Result<WidgetValuesModel> result) => new()
    {
        FromUtc = result.Data.Values.LastOrDefault()?.ProcessedAtUtc,
        ToUtc = result.Data.Values.FirstOrDefault()?.ProcessedAtUtc,
        Page = result.Data.Page,
        PageSize = result.Data.PageSize,
        TotalCount = result.Data.TotalCount,
        Items =
        [
            .. result.Data.Values.Select(value => new WidgetValueDto
            {
                ProcessedAtUtc = value.ProcessedAtUtc,
                Value = value.Value
            })
        ]
    };
}
