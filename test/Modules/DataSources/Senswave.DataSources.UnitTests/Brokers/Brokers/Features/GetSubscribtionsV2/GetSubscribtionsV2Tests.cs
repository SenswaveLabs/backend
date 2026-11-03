using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtionsV2;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.UnitTests.Brokers.Brokers.Features.GetSubscribtionsV2;

[Trait("Collection", "UnitTests")]
public class GetSubscribtionsV2Tests
{
    private readonly Mock<ISubscribtionQueryRepository> _repositoryMock = new();

    [Fact]
    public async Task Handle_WhenBrokerNotFound_ReturnsFailure()
    {
        // Arrange
        var query = new GetSubscribtionsV2Query
        {
            UserId = Guid.NewGuid(),
            BrokerId = Guid.NewGuid(),
            Page = 1,
            Size = 10
        };

        _repositoryMock.Setup(x => x.BrokerExists(query.BrokerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new GetSubscribtionsV2QueryHandler(_repositoryMock.Object, NullLogger<GetSubscribtionsV2QueryHandler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_WhenNoSubscribtionsFound_ReturnsSuccessWithEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        var query = new GetSubscribtionsV2Query
        {
            UserId = userId,
            BrokerId = brokerId,
            Page = 1,
            Size = 10
        };

        _repositoryMock.Setup(x => x.BrokerExists(brokerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _repositoryMock.Setup(x => x.GetSubscribtions(userId, brokerId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Subscribtion>());

        var handler = new GetSubscribtionsV2QueryHandler(_repositoryMock.Object, NullLogger<GetSubscribtionsV2QueryHandler>.Instance);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task Handle_WhenSubscribtionsFound_ReturnsSuccessWithSubscribtions()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        var query = new GetSubscribtionsV2Query
        {
            UserId = userId,
            BrokerId = brokerId,
            Page = 1,
            Size = 10
        };

        var subscription = new Subscribtion
        {
            Id = Guid.NewGuid(),
            BrokerId = brokerId,
            Topic = "test/topic"
        };

        _repositoryMock.Setup(x => x.BrokerExists(brokerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _repositoryMock.Setup(x => x.GetSubscribtions(userId, brokerId, 0, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Subscribtion> { subscription });

        var handler = new GetSubscribtionsV2QueryHandler(_repositoryMock.Object, NullLogger<GetSubscribtionsV2QueryHandler>.Instance);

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
        var validator = new GetSubscribtionsV2Validator();
        var query = new GetSubscribtionsV2Query
        {
            UserId = Guid.NewGuid(),
            BrokerId = Guid.NewGuid(),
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
        var validator = new GetSubscribtionsV2Validator();
        var query = new GetSubscribtionsV2Query
        {
            UserId = Guid.NewGuid(),
            BrokerId = Guid.NewGuid(),
            Page = page,
            Size = size
        };

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
    }
}
