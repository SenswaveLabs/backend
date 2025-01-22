using Refit;
using Senswave.Devices.Api.Dashboards.CreateDashboard;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IDashboardClient
{
    [Post("/v1/devices/dashboards")]
    Task<DashboardCreatedResponse> CreateDashboard([Authorize(scheme: "Bearer")] string token, CreateDashboardRequest home);
}
