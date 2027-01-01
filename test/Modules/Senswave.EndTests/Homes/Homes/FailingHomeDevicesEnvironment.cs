using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

public sealed class FailingHomeDevicesEnvironment : BaseTestEnvironment
{
    public const string ErrorCode = "HomeDevicesFailedInTest";

    public Mock<IDeviceCommandRepository> Repository { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services => services.ReplaceService(Repository.Object));
    }
}
