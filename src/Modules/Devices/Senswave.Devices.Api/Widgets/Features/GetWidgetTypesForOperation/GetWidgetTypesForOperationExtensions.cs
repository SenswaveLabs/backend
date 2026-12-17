using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Widgets.Availability;
using Senswave.Devices.Domain.Widgets.Extensions;

namespace Senswave.Devices.Api.Widgets.Features.GetWidgetTypesForOperation;

internal static class GetWidgetTypesForOperationExtensions
{
    public static GetWidgetTypesForOperationResponse ToResponse(this Result<List<WidgetTypeAvailability>> result, Guid operationId) => new()
    {
        OperationId = operationId,

        Available = result.Data
            .Where(x => x.IsAvailable)
            .Select(x => new AvailableWidgetTypeDto
            {
                Type = x.Type.FromWidgetType()
            })
            .ToList(),

        Unavailable = result.Data
            .Where(x => !x.IsAvailable)
            .Select(x => new UnavailableWidgetTypeDto
            {
                Type = x.Type.FromWidgetType(),
                UnavailabilityReasons = x.UnavailabilityReasons
                    .Select(reason => new WidgetTypeReasonDto
                    {
                        Code = reason.Code,
                        Description = reason.Description
                    })
                    .ToList()
            })
            .ToList(),
    };
}
