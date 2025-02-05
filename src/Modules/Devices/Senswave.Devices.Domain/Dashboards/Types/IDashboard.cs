using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Models;

namespace Senswave.Devices.Domain.Dashboards.Types;

public interface IDashboard
{
    Task<Result<DisplayDashboardModel>> ToDisplay(CancellationToken cancellationToken);
    Dashboard ToDashboard();
    Task<Result> Validate();
}
