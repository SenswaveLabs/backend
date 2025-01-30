using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Dashboards.Entities;

namespace Senswave.Devices.Domain.Dashboards.Types;

public interface IDashboard
{
    Dashboard ToDashboard();
    Task<Result> Validate();
}
