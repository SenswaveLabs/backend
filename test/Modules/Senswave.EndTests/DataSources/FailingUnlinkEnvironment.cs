using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.DataSources;

public sealed class FailingUnlinkEnvironment : BaseTestEnvironment
{
    public const string ErrorCode = "UnlinkFailedInTest";

    public Mock<IDataPointCommandRepository> Repository { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        Repository
            .Setup(x => x.Unlink(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<UnlinkedOperation>>.Failure(
                Error.ServerError(ErrorCode, "Operations can not be unlinked.")));

        builder.ConfigureTestServices(services => services.ReplaceService(Repository.Object));
    }
}
