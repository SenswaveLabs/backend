using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

public sealed class UnavailableBrokersEnvironment : BaseTestEnvironment
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        var repository = new Mock<IBrokerQueryRepository>();
        repository
            .Setup(x => x.GetBrokerNames(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Data sources are not available."));

        builder.ConfigureTestServices(services => services.ReplaceService(repository.Object));
    }
}
