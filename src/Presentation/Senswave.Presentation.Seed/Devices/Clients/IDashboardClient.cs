using Refit;
using Senswave.Devices.Api.Dashboards.Features.PostDashboard;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IDashboardClient
{
    [Post("/devices/dashboards")]
    Task<DashboardCreatedResponse> CreateDashboard([Authorize(scheme: "Bearer")] string token, CreateDashboardRequest home);
}
