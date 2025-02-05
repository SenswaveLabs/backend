using Senswave.Devices.Domain.Dashboards.Factories;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.UnitTests.Widgets;

namespace Senswave.Devices.UnitTests.Dashboards.Types;

public abstract class BaseDashboardTest : BaseWidgetTests
{
    protected readonly DashboardFactory dashboardFactory;

    protected readonly Mock<IDashboardsQueryRespository> dashboardQueryRepository;

    protected BaseDashboardTest()
    {
        dashboardQueryRepository = new();
        var logger = new Mock<ILogger<DashboardFactory>>();
        dashboardFactory = new DashboardFactory(dashboardQueryRepository.Object, widgetFactory, logger.Object);
    }
}
