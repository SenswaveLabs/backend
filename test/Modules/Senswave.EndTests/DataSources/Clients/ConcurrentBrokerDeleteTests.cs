using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.DataSources.Clients;

[Trait("Collection", "EndTest")]
public class ConcurrentBrokerDeleteTests(MockedClientProxyEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<MockedClientProxyEnvironment>
{
    [Fact]
    public async Task DeleteStopsClientThatStartedWhileBrokerWasDeleted()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        factory.Proxy
            .SetupSequence(x => x.ClientExists(broker, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure([]))
            .ReturnsAsync(Result.Success());
        factory.Proxy
            .Setup(x => x.Stop(broker, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Guid>.Success(Guid.NewGuid()));

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        factory.Proxy.Verify(x => x.Stop(broker, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteSucceedsWhenTheSecondClientStopThrows()
    {
        // Arrange
        var client = await AuthorizedUser();
        var broker = await PostBroker();
        factory.Proxy
            .SetupSequence(x => x.ClientExists(broker, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure([]))
            .ThrowsAsync(new RequestTimeoutException());

        // Act
        var response = await client.DeleteAsync($"{Paths.BrokersPath}/{broker}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{Paths.BrokersPath}/{broker}")).StatusCode);
    }

    [Fact]
    public async Task StartStopsClientWhenBrokerWasDeletedWhileItWasConnecting()
    {
        // Arrange
        var client = await AuthorizedUser();
        var brokerId = await PostBroker();
        factory.Proxy
            .Setup(x => x.ClientExists(brokerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure([]));
        factory.Proxy
            .Setup(x => x.Start(It.Is<Broker>(b => b.Id == brokerId), It.IsAny<Guid>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                using var scope = Factory.Server.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
                await context.Brokers.Where(x => x.Id == brokerId).ExecuteDeleteAsync();

                return Result.Success();
            });
        factory.Proxy
            .Setup(x => x.Stop(brokerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<Guid>.Success(Guid.NewGuid()));
        var request = RequestFactory.CreateStartClient(username: "TestTest123!", password: "TestTest123!").Serialize();

        // Act
        var response = await client.PostAsync(Paths.ClientsPath(brokerId), request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());
        Assert.Equal(["BrokerNotFound"], codes);
        factory.Proxy.Verify(x => x.Stop(brokerId, It.IsAny<CancellationToken>()), Times.Once);
    }
}
