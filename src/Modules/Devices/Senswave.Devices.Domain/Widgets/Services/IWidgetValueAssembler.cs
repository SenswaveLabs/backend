using Senswave.Abstractions.Resulting;

namespace Senswave.Devices.Domain.Widgets.Services;

public interface IWidgetValueAssembler
{
    Task<Result<string>> AssembleValue(Guid widgetId, string value, CancellationToken cancellationToken);
}
