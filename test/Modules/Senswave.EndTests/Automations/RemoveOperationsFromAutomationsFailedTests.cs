using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class RemoveOperationsFromAutomationsFailedTests(FailingOperationsRemovalEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<FailingOperationsRemovalEnvironment>
{
    [Fact]
    public async Task AnswersWithAnErrorWhenTheOperationsCanNotBeRemoved()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<IRequestClient<RemoveOperationsFromAutomationsRequest>>();

        // Act
        var response = await client.GetResponse<RemoveOperationsFromAutomationsResponse>(
            new RemoveOperationsFromAutomationsRequest { OperationIdToName = new() { [Guid.NewGuid()] = "Temperature" } });

        // Assert
        Assert.True(response.Message.IsFailure);
        Assert.Equal("RemoveOperationsFromAutomationsFailed", response.Message.Error.Code);
    }
}
