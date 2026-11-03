using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokersV2;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;

namespace Senswave.DataSources.UnitTests.Brokers.Brokers.Features.GetBrokersV2;

[Trait("Collection", "UnitTests")]
public class GetBrokersV2Tests
{
    private readonly Mock<IBrokerQueryRepository> _repositoryMock = new();

    [Fact]
    public async Task Handle_WhenNoBrokersFound_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetBrokersV2Query
        {
            UserId = userId,
            Page = 1,
            Size = 10
        };

        _repositoryMock.Setup(x => x.GetBrokers(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Broker>());

        var handler = new GetBrokersV2QueryHandler(_repositoryMock.Object, NullLogger<GetBrokersV2QueryHandler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task Handle_WhenBrokersFound_ReturnsSuccessWithBrokers()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetBrokersV2Query
        {
            UserId = userId,
            Page = 1,
            Size = 10
        };

        var broker = new Broker
        {
            Id = Guid.NewGuid(),
            OwnerId = userId,
            Name = "Test Broker",
            BrokerInfo = new BrokerInfo
            {
                Url = "localhost",
                Port = 1883,
                ClientName = "test-client"
            }
        };

        _repositoryMock.Setup(x => x.GetBrokers(userId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Broker> { broker });

        var handler = new GetBrokersV2QueryHandler(_repositoryMock.Object, NullLogger<GetBrokersV2QueryHandler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
    }

    [Fact]
    public void Validator_WhenValidQuery_ReturnsValid()
    {
        // Arrange
        var validator = new GetBrokersV2Validator();
        var query = new GetBrokersV2Query
        {
            UserId = Guid.NewGuid(),
            Page = 1,
            Size = 10
        };

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(-1, 5)]
    public void Validator_WhenInvalidPageOrSize_ReturnsInvalid(int page, int size)
    {
        // Arrange
        var validator = new GetBrokersV2Validator();
        var query = new GetBrokersV2Query
        {
            UserId = Guid.NewGuid(),
            Page = page,
            Size = size
        };

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
    }
}
