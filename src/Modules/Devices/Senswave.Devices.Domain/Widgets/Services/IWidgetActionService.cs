using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetActionService
{
    Task<Result<string>> AssembleValue(Guid widgetId, string value, CancellationToken cancellationToken);
}
