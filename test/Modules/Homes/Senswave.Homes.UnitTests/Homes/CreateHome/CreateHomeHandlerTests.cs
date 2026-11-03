using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Homes.Application.Homes.Features.CreateHome;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Options;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.DataSource.BrokerAccess;
using Senswave.Integration.Shared;
using Senswave.Integration.Homes.Events;

namespace Senswave.Homes.UnitTests.Homes.CreateHome;

public class CreateHomeHandlerTests
{
    private readonly Mock<IOptions<HomeModuleOptions>> _optionsMock = new();
    private readonly Mock<IHomeQueryRepository> _queryRepositoryMock = new();
    private readonly Mock<IHomeCommandRepository> _commandRepositoryMock = new();
    private readonly Mock<IRequestClient<BrokerAccessRequest>> _requestClientMock = new();
    private readonly Mock<IPublishMessageBus> _messageBusMock = new();
    private readonly Mock<ILogger<CreateHomeHandler>> _loggerMock = new();
    private readonly CreateHomeHandler _handler;

    public CreateHomeHandlerTests()
    {
        _optionsMock.Setup(o => o.Value).Returns(new HomeModuleOptions
        {
            Limits = new LimitsOptions { Homes = 5 }
        });

        _commandRepositoryMock.Setup(r => r.CreateHome(It.IsAny<Home>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        _messageBusMock.Setup(bus => bus.Publish(It.IsAny<HomeChangedEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new CreateHomeHandler(
            _optionsMock.Object,
            _queryRepositoryMock.Object,
            _commandRepositoryMock.Object,
            _requestClientMock.Object,
            _messageBusMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateHome_WithoutDataSource_Success()
    {
        // Arrange
        var command = new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "My Home",
            Icon = "icon"
        };

        _commandRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _queryRepositoryMock.Setup(r => r.CountOwnedHomesByUser(command.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Null(result.Data.DataSourceReference);
        Assert.Equal(command.Name, result.Data.Name);
        _messageBusMock.Verify(bus => bus.Publish(It.Is<HomeChangedEvent>(update =>
            update.HomeId == result.Data.Id &&
            update.Resource == HomeChangeResource.Topology &&
            update.Change == HomeChangeKind.Created &&
            update.TargetUserIds.SequenceEqual(new[] { command.UserId })), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateHome_WithValidDataSource_Success()
    {
        // Arrange
        var dataSourceId = Guid.NewGuid();
        var command = new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "My Home",
            Icon = "icon",
            DataSourceId = dataSourceId
        };

        _commandRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _queryRepositoryMock.Setup(r => r.CountOwnedHomesByUser(command.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var responseMock = new Mock<Response<BrokerAccessResponse>>();
        responseMock.Setup(r => r.Message).Returns(new BrokerAccessResponse { StatusCode = InternalRequestStatus.Success });

        _requestClientMock.Setup(x => x.GetResponse<BrokerAccessResponse>(
                It.Is<BrokerAccessRequest>(req => req.BrokerId == dataSourceId && req.UserId == command.UserId),
                It.IsAny<CancellationToken>(),
                default))
            .ReturnsAsync(responseMock.Object);

        _commandRepositoryMock.Setup(r => r.CountHomeByDataSourceId(dataSourceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.DataSourceReference);
        Assert.Equal(dataSourceId, result.Data.DataSourceReference.DataSourceId);
    }

    [Fact]
    public async Task CreateHome_WithUnownedDataSource_ReturnsFailure()
    {
        // Arrange
        var dataSourceId = Guid.NewGuid();
        var command = new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "My Home",
            Icon = "icon",
            DataSourceId = dataSourceId
        };

        _commandRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var responseMock = new Mock<Response<BrokerAccessResponse>>();
        responseMock.Setup(r => r.Message).Returns(new BrokerAccessResponse { StatusCode = InternalRequestStatus.Failure });

        _requestClientMock.Setup(x => x.GetResponse<BrokerAccessResponse>(
                It.IsAny<BrokerAccessRequest>(),
                It.IsAny<CancellationToken>(),
                default))
            .ReturnsAsync(responseMock.Object);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "DataSourceIsNotOwned");
        _messageBusMock.Verify(bus => bus.Publish(It.IsAny<HomeChangedEvent>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateHome_WithAlreadyUsedDataSource_ReturnsFailure()
    {
        // Arrange
        var dataSourceId = Guid.NewGuid();
        var command = new CreateHomeCommand
        {
            UserId = Guid.NewGuid(),
            Name = "My Home",
            Icon = "icon",
            DataSourceId = dataSourceId
        };

        _commandRepositoryMock.Setup(r => r.HomeExists(command.UserId, command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var responseMock = new Mock<Response<BrokerAccessResponse>>();
        responseMock.Setup(r => r.Message).Returns(new BrokerAccessResponse { StatusCode = InternalRequestStatus.Success });

        _requestClientMock.Setup(x => x.GetResponse<BrokerAccessResponse>(
                It.IsAny<BrokerAccessRequest>(),
                It.IsAny<CancellationToken>(),
                default))
            .ReturnsAsync(responseMock.Object);

        _commandRepositoryMock.Setup(r => r.CountHomeByDataSourceId(dataSourceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == "DataSourceAlreadyUsed");
    }
}
