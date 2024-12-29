using Refit;
using Senswave.Devices.Api.Widgets.Features.PostWidget;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IWidgetClient
{
    [Post("/devices/widgets")]
    Task<WidgetCreatedResponse> CreateWidget([Authorize(scheme: "Bearer")] string token, CreateWidgetRequest home);
}
