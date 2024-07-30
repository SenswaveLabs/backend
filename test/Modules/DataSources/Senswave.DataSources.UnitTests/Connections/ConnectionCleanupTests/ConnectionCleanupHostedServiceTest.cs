using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Application.Connection.Features.ConnectionCleanup;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.UnitTests.Connections.ConnectionCleanupTests;


////TODO: Fix
//public class ConnectionCleanupHostedServiceTest
//{
//    private readonly Mock<IServiceScope> _serviceScope;
//    private readonly Mock<IServiceProvider> _internalServiceProvider;
//    private readonly Mock<IServiceScopeFactory> _serviceScopeFactoryMock;

//    private readonly Mock<IConnectionClientService> _connectionClientServiceMock;
//    private readonly Mock<IConnectionHostingRepository> _connectionHostingRepository;
//    private readonly Mock<IOptions<ConnectionCleanupConfiguration>> _connectionCleanupOptions;

//    private readonly ConnectionCleanupHostedService _worker;

//    public ConnectionCleanupHostedServiceTest()
//    {
//        _serviceScopeFactoryMock = new();
//        _serviceScope = new();
//        _internalServiceProvider = new();

//        _connectionClientServiceMock = new();
//        _connectionHostingRepository = new();
//        _connectionCleanupOptions = new();

//        _connectionCleanupOptions.Setup(x => x.Value)
//            .Returns(new ConnectionCleanupConfiguration
//            {
//                BatchSize = 5,
//                CleanupSpanMinutes = 1/60,
//                ConnectionSpanMinutes = 1
//            });

//        _internalServiceProvider.Setup(x => x.GetService(typeof(IConnectionHostingRepository)))
//            .Returns(_connectionHostingRepository.Object);

//        _serviceScope
//            .Setup(x => x.ServiceProvider)
//            .Returns(_internalServiceProvider.Object);

//        _serviceScopeFactoryMock
//            .Setup(x => x.CreateScope())
//            .Returns(_serviceScope.Object);

//        _worker = new ConnectionCleanupHostedService(
//            _connectionClientServiceMock.Object,
//            _serviceScopeFactoryMock.Object,
//            _connectionCleanupOptions.Object,
//            new Mock<ILogger<ConnectionCleanupHostedService>>().Object);
//    }

//    [Fact]
//    public async Task WorkerIsNotRemovingWorkingConnections()
//    {
//        // Arrange
//        var guid = Guid.NewGuid();
//        var requestedConnectionExistance = false;
//        var isRemoved = false;

//        _connectionHostingRepository.Setup(x => x.GetBrokers(0, 5, It.IsAny<CancellationToken>()))
//            .Returns(Task.FromResult(new List<ConnectionClientIdentifier>
//            {
//                new() {
//                    ConnectionId = guid
//                }
//            }));

//        _connectionClientServiceMock
//            .Setup(x => x.ConnectionExists(guid))
//            .Returns(() =>
//            {
//                requestedConnectionExistance = true;
//                return false;
//            });

//        var mockClient = new Mock<IConnectionClient>();

//        mockClient.Setup(x => x.IsWorking)
//            .Returns(true);

//        _connectionClientServiceMock
//            .Setup(x => x.GetConnection(guid))
//            .Returns(Result<IConnectionClient>.Success(mockClient.Object));

//        _connectionClientServiceMock.Setup(x => x.StopAndRemoveConnection(guid))
//            .Returns(() =>
//            {
//                isRemoved = true;

//                var result = Result<IConnectionClient>.Success(mockClient.Object) as IResult<IConnectionClient>;
//                return Task.FromResult(result);
//            });

//        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

//        // Act
//        await _worker.StopOutdatedConnections(cancellationToken);

//        // Assert
//        Assert.True(requestedConnectionExistance);
//        Assert.False(isRemoved);
//    }

//    [Fact]
//    public async Task WorkerRemovesConnections()
//    {
//        // Arrange
//        var guid = Guid.NewGuid();
//        var requestedConnectionExistance = false;
//        var isRemoved = false;

//        _connectionHostingRepository.Setup(x => x.GetBrokers(0, 5, It.IsAny<CancellationToken>()))
//            .Returns(Task.FromResult(new List<ConnectionClientIdentifier>
//            {
//                new() {
//                    ConnectionId = guid
//                }
//            }));

//        _connectionClientServiceMock
//            .Setup(x => x.ConnectionExists(guid))
//            .Returns(() =>
//            {
//                requestedConnectionExistance = true;
//                return true;
//            });

//        var mockClient = new Mock<IConnectionClient>();

//        mockClient.Setup(x => x.IsWorking)
//            .Returns(false);

//        mockClient.Setup(x => x.StoppedWorkingUtc)
//            .Returns(DateTime.UtcNow - TimeSpan.FromMinutes(30));

//        _connectionClientServiceMock
//            .Setup(x => x.GetConnection(guid))
//            .Returns(Result<IConnectionClient>.Success(mockClient.Object));

//        _connectionClientServiceMock.Setup(x => x.StopAndRemoveConnection(guid))
//            .Returns(() =>
//            {
//                isRemoved = true;

//                var result = Result<IConnectionClient>.Success(mockClient.Object) as IResult<IConnectionClient>;
//                return Task.FromResult(result);
//            });

//        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

//        // Act
//        await _worker.StopOutdatedConnections(cancellationToken);

//        // Assert
//        Assert.True(requestedConnectionExistance);
//        Assert.True(isRemoved);
//    }

//    [Fact]
//    public async Task WokrerDoesNothingIfConnectionIsNotCreated()
//    {
//        // Arrange
//        var guid = Guid.NewGuid();
//        var requestedConnectionExistance = false;
//        var askedToGetConnection = false;

//        _connectionHostingRepository.Setup(x => x.GetBrokers(0, 5, It.IsAny<CancellationToken>()))
//            .Returns(Task.FromResult(new List<ConnectionClientIdentifier>
//            {
//                new() {
//                    ConnectionId = guid
//                }
//            }));

//        _connectionClientServiceMock
//            .Setup(x => x.ConnectionExists(guid))
//            .Returns(() =>
//            {
//                requestedConnectionExistance = true;
//                return false;
//            });

//        var mockClient = new Mock<IConnectionClient>();

//        mockClient.Setup(x => x.IsWorking)
//            .Returns(false);

//        mockClient.Setup(x => x.StoppedWorkingUtc)
//            .Returns(DateTime.UtcNow - TimeSpan.FromMinutes(30));

//        _connectionClientServiceMock
//            .Setup(x => x.GetConnection(guid))
//            .Returns(() =>
//            {
//                askedToGetConnection = true;

//                return Result<IConnectionClient>.Success(mockClient.Object);
//            });

//        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

//        // Act
//        await _worker.StopOutdatedConnections(cancellationToken);

//        // Assert
//        Assert.True(requestedConnectionExistance);
//        Assert.False(askedToGetConnection);
//    }

//    [Fact]
//    public async Task WorkerIsNotRemovingConnectionsTooFast()
//    {
//        // Arrange
//        var guid = Guid.NewGuid();
//        var requestedConnectionExistance = false;
//        var askedToGetConnection = false;
//        var requestedOnce = false;
//        var requestedTwice = false;
//        var removed = false;

//        _connectionHostingRepository.Setup(x => x.GetBrokers(0, 5, It.IsAny<CancellationToken>()))
//            .Returns(Task.FromResult(new List<ConnectionClientIdentifier>
//            {
//                new() {
//                    ConnectionId = guid
//                }
//            }));

//        _connectionClientServiceMock
//            .Setup(x => x.ConnectionExists(guid))
//            .Returns(() =>
//            {
//                requestedConnectionExistance = true;
//                return true;
//            });

//        var mockClient = new Mock<IConnectionClient>();

//        mockClient.Setup(x => x.IsWorking)
//            .Returns(false);

//        mockClient.Setup(x => x.StoppedWorkingUtc)
//            .Returns(() =>
//            {
//                if (!requestedOnce)
//                {
//                    requestedOnce = true;
//                    return DateTime.UtcNow;
//                }

//                requestedTwice = true;
//                return DateTime.UtcNow - TimeSpan.FromMinutes(30);
//            });

//        _connectionClientServiceMock
//            .Setup(x => x.GetConnection(guid))
//            .Returns(() =>
//            {
//                askedToGetConnection = true;

//                return Result<IConnectionClient>.Success(mockClient.Object);
//            });

//        _connectionClientServiceMock
//            .Setup(x => x.StopAndRemoveConnection(guid))
//            .Returns(() =>
//            {
//                removed = true;
//                var result = Result<IConnectionClient>.Success(mockClient.Object) as IResult<IConnectionClient>;
//                return Task.FromResult(result);
//            });

//        var delay = 4; // For debuging change to 120 seconds

//        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(delay)).Token;

//        // Act
//        await Assert.ThrowsAsync<TaskCanceledException>(async () => await _worker.StartMonitoring(cancellationToken));

//        // Assert
//        Assert.True(requestedConnectionExistance);
//        Assert.True(requestedOnce);
//        Assert.True(requestedTwice);
//        Assert.True(askedToGetConnection);
//        Assert.True(removed);
//    }

//    [Fact]
//    public async Task AsksForNextBatch()
//    {
//        // Arrange
//        var guid = Guid.NewGuid();
//        var requestedConnectionExistance = false;
//        var isRemoved = false;
//        var secondBatchRequested = false;

//        _connectionHostingRepository.Setup(x => x.GetBrokers(0, 5, It.IsAny<CancellationToken>()))
//            .Returns(Task.FromResult(new List<ConnectionClientIdentifier>
//            {
//                new() {
//                    ConnectionId = Guid.NewGuid(),
//                },
//                new() {
//                    ConnectionId = Guid.NewGuid(),
//                },
//                new() {
//                    ConnectionId = Guid.NewGuid(),
//                },
//                new() {
//                    ConnectionId = Guid.NewGuid(),
//                },
//                new() {
//                    ConnectionId = Guid.NewGuid(),
//                }
//            }));

//        _connectionHostingRepository.Setup(x => x.GetBrokers(1, 5, It.IsAny<CancellationToken>()))
//            .Returns(() =>
//            {
//                secondBatchRequested = true;

//                return Task.FromResult(new List<ConnectionClientIdentifier>
//                {
//                    new() { ConnectionId = guid, },
//                });
//            });

//        _connectionClientServiceMock
//            .Setup(x => x.ConnectionExists(guid))
//            .Returns(() =>
//            {
//                requestedConnectionExistance = true;
//                return true;
//            });

//        var mockClient = new Mock<IConnectionClient>();

//        mockClient.Setup(x => x.IsWorking)
//            .Returns(false);

//        mockClient.Setup(x => x.StoppedWorkingUtc)
//            .Returns(DateTime.UtcNow - TimeSpan.FromMinutes(30));

//        _connectionClientServiceMock
//            .Setup(x => x.GetConnection(guid))
//            .Returns(Result<IConnectionClient>.Success(mockClient.Object));

//        _connectionClientServiceMock.Setup(x => x.StopAndRemoveConnection(guid))
//            .Returns(() =>
//            {
//                isRemoved = true;

//                var result = Result<IConnectionClient>.Success(mockClient.Object) as IResult<IConnectionClient>;
//                return Task.FromResult(result);
//            });

//        var cancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token;

//        // Act
//        await _worker.StopOutdatedConnections(cancellationToken);

//        // Assert
//        Assert.True(secondBatchRequested);
//        Assert.True(requestedConnectionExistance);
//        Assert.True(isRemoved);

//    }
//}
