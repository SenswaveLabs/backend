using MassTransit;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Operations.Features.CreateOperation;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.DataSource.DeleteSubscription;
using Senswave.Integration.Homes.HomeDataSource;
using Senswave.Integration.Devices.Events;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Features;

[Trait("Collection", "UnitTests")]
public class CreateOperationHandlerTests
{
    private readonly Mock<IOperationAccessService> _accessService = new();
    private readonly Mock<IOperationQueryRepository> _queryRepository = new();
    private readonly Mock<IOperationCommandRepository> _commandRepository = new();
    private readonly Mock<IRequestClient<HomeDataSourceRequest>> _defaultBrokerClient = new();
    private readonly Mock<IRequestClient<CreateSubscriptionRequest>> _subscriptionClient = new();
    private readonly Mock<IRequestClient<DeleteSubscriptionRequest>> _deleteSubscriptionClient = new();
    private readonly Mock<ILogger<CreateOperationHandler>> _logger = new();
    private readonly Mock<IPublishMessageBus> _messageBus = new();
    private readonly IOptions<DevicesOptions> _options = Microsoft.Extensions.Options.Options.Create(new DevicesOptions
    {
        Limits = new LimitsOptions
        {
            OperationsPerDevice = 10
        }
    });

    private readonly OperationFactory _factory;

    public CreateOperationHandlerTests()
    {
        var operationLogger = new Mock<ILogger<IOperation>>();
        var factoryLogger = new Mock<ILogger<OperationFactory>>();
        _factory = new OperationFactory(operationLogger.Object, factoryLogger.Object);
    }

    [Fact]
    public async Task WhenUserHasNoAccess_ReturnsFailureWithoutCallingBroker()
    {
        var handler = CreateHandler();
        var command = CreateCommand();
        _accessService.Setup(a => a.CanManageDevice(command.UserId, command.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(CreateOperationErrors.NoAccess));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        _subscriptionClient.Verify(s => s.GetResponse<CreateSubscriptionResponse>(It.IsAny<CreateSubscriptionRequest>(), It.IsAny<CancellationToken>(), default), Times.Never);
    }

    [Fact]
    public async Task WhenLimitReached_ReturnsFailureBeforeCallingBroker()
    {
        var handler = CreateHandler();
        var command = CreateCommand();
        SetupDeviceAndBroker(command);

        _queryRepository.Setup(q => q.CountOperationsByDevice(command.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10); // Limit is 10

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains(result.Errors, e => e.Code == CreateOperationErrors.OperationsLimitReached.Code);
        _subscriptionClient.Verify(s => s.GetResponse<CreateSubscriptionResponse>(It.IsAny<CreateSubscriptionRequest>(), It.IsAny<CancellationToken>(), default), Times.Never);
    }

    [Fact]
    public async Task WhenDbCreationFails_CompensatesSubscription()
    {
        var handler = CreateHandler();
        var command = CreateCommand();
        SetupDeviceAndBroker(command);

        var subscriptionId = Guid.NewGuid();
        var subResponseMock = new Mock<Response<CreateSubscriptionResponse>>();
        subResponseMock.Setup(r => r.Message).Returns(new CreateSubscriptionResponse
        {
            SubscriptionId = subscriptionId,
            Created = true
        });
        _subscriptionClient.Setup(s => s.GetResponse<CreateSubscriptionResponse>(It.IsAny<CreateSubscriptionRequest>(), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(subResponseMock.Object);

        var delResponseMock = new Mock<Response<DeleteSubscriptionResponse>>();
        delResponseMock.Setup(r => r.Message).Returns(new DeleteSubscriptionResponse());
        _deleteSubscriptionClient.Setup(d => d.GetResponse<DeleteSubscriptionResponse>(
            It.Is<DeleteSubscriptionRequest>(r => r.SubscriptionId == subscriptionId), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(delResponseMock.Object);

        _commandRepository.Setup(c => c.CreateOperation(command.DeviceId, It.IsAny<Operation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(Error.Failure("DbError", "DB failed")));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        _deleteSubscriptionClient.Verify(d => d.GetResponse<DeleteSubscriptionResponse>(
            It.Is<DeleteSubscriptionRequest>(r => r.SubscriptionId == subscriptionId), It.IsAny<CancellationToken>(), default), Times.Once);
        _messageBus.Verify(m => m.Publish(It.IsAny<DeviceConfigurationChangedEvent>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task WhenSuccess_PublishesOperationsConfigurationChange()
    {
        var handler = CreateHandler();
        var command = CreateCommand();
        SetupDeviceAndBroker(command);

        var subscriptionId = Guid.NewGuid();
        var subResponseMock = new Mock<Response<CreateSubscriptionResponse>>();
        subResponseMock.Setup(r => r.Message).Returns(new CreateSubscriptionResponse
        {
            SubscriptionId = subscriptionId,
            Created = true
        });
        _subscriptionClient.Setup(s => s.GetResponse<CreateSubscriptionResponse>(It.IsAny<CreateSubscriptionRequest>(), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(subResponseMock.Object);

        _commandRepository.Setup(c => c.CreateOperation(command.DeviceId, It.IsAny<Operation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        _messageBus.Verify(m => m.Publish(
            It.Is<DeviceConfigurationChangedEvent>(e =>
                e.DeviceId == command.DeviceId &&
                e.ChangeType == DeviceConfigurationChangeType.Operations &&
                e.Change == DeviceChangeKind.Created &&
                e.EventId != Guid.Empty &&
                e.OccurredAtUtc != default),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private CreateOperationHandler CreateHandler() => new(
        _factory,
        _accessService.Object,
        _queryRepository.Object,
        _commandRepository.Object,
        _options,
        _defaultBrokerClient.Object,
        _subscriptionClient.Object,
        _deleteSubscriptionClient.Object,
        _logger.Object,
        _messageBus.Object);

    private static CreateOperationCommand CreateCommand() => new()
    {
        DeviceId = Guid.NewGuid(),
        UserId = Guid.NewGuid(),
        Name = "TestOperation",
        Topic = "home/device/test",
        Type = OperationType.Boolean,
        Configuration = new JsonObject
        {
            ["defaultValue"] = true
        }
    };

    private void SetupDeviceAndBroker(CreateOperationCommand command)
    {
        _accessService.Setup(a => a.CanManageDevice(command.UserId, command.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        var homeId = Guid.NewGuid();
        var device = new Device
        {
            Id = command.DeviceId,
            HomeReference = new HomeReference { HomeId = homeId },
            Name = "TestDevice",
            Icon = "icon"
        };
        _commandRepository.Setup(c => c.GetDevice(command.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(device);

        var brokerResponseMock = new Mock<Response<HomeDataSourceResponse>>();
        brokerResponseMock.Setup(r => r.Message).Returns(new HomeDataSourceResponse
        {
            DataSourceId = Guid.NewGuid()
        });
        _defaultBrokerClient.Setup(d => d.GetResponse<HomeDataSourceResponse>(It.IsAny<HomeDataSourceRequest>(), It.IsAny<CancellationToken>(), default))
            .ReturnsAsync(brokerResponseMock.Object);

        _queryRepository.Setup(q => q.CountOperationsByDevice(command.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
    }
}
