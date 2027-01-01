using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Automations.Domain.Services;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Automations;

public sealed class FailingOperationsRemovalEnvironment : BaseTestEnvironment
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        var service = new Mock<IAutomationOperationsService>();
        service
            .Setup(x => x.RemoveOperations(It.IsAny<IReadOnlyDictionary<Guid, string>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Operations can not be removed in this test."));

        builder.ConfigureTestServices(services => services.ReplaceService(service.Object));
    }
}
