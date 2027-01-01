using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Repositories;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

public sealed class FailingHomeAutomationsEnvironment : BaseTestEnvironment
{
    public const string ErrorCode = "HomeAutomationsFailedInTest";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        var repository = new Mock<ICommandAutomationRepository>();
        repository
            .Setup(x => x.DeleteHomeReferences(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(Error.ServerError(ErrorCode, "Automations can not be deleted.")));

        builder.ConfigureTestServices(services => services.ReplaceService(repository.Object));
    }
}
