using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.Devices.Features.DisplayDevices;
using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.IntegrationTests.Utils;

namespace Senswave.Devices.UnitTests.Devices.Features.DisplayDevices;

[Trait("Collection", "IntegrationTests")]
public class DisplayDevicesTests
{  
    private readonly Mock<IDeviceQueryRepository> _devicesQueryRepositoryMock;
    private readonly IDeviceTileInterpreter _interpreter;
    private readonly Mock<ILogger<DisplayDevicesHandler>> _loggerMock;
    private readonly Mock<IDeviceAccessService> _accessService;
    private readonly Mock<IDeviceQueryRepository> _repositoryMock;
    private readonly DisplayDevicesHandler _handler;

    public DisplayDevicesTests()
    {
        var interperterLoggerMock = new Mock<ILogger<DeviceTileInterpreter>>();
        _repositoryMock = new();
        _interpreter = new DeviceTileInterpreter(_repositoryMock.Object, interperterLoggerMock.Object);

        _devicesQueryRepositoryMock = new Mock<IDeviceQueryRepository>();
        _loggerMock = new Mock<ILogger<DisplayDevicesHandler>>();
        _accessService = new();

        _accessService.Setup(x => x.CanDisplayHome(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());

        _handler = new DisplayDevicesHandler(
            _accessService.Object,
            _devicesQueryRepositoryMock.Object,
            _interpreter,
            _loggerMock.Object);
    }

    [Fact]
    public async Task InvalidPageOrSizeShouldRetrieveAllDevices()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeReferenceId = Guid.NewGuid();
        var query = new DisplayDevicesQuery { Page = -1, Size = -1, UserId = userId, HomeReferenceId = homeReferenceId };
        var devices = new List<Device> { DevicesUtils.Device, DevicesUtils.Device };
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevicesWithTiles(homeReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(devices);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data.Count);
        _devicesQueryRepositoryMock.Verify(repo => repo.GetDevicesWithTiles(homeReferenceId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EmptyPageOrSizeShouldRetrieveAllDevices()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeReferenceId = Guid.NewGuid();
        var query = new DisplayDevicesQuery { UserId = userId, HomeReferenceId = homeReferenceId };
        var devices = new List<Device> { DevicesUtils.Device, DevicesUtils.Device, DevicesUtils.Device };
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevicesWithTiles(homeReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(devices);



        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Data.Count);
        _devicesQueryRepositoryMock.Verify(repo => repo.GetDevicesWithTiles(homeReferenceId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ValidPageAndSizeShouldRetrievePaginatedDevices()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeReferenceId = Guid.NewGuid();
        var query = new DisplayDevicesQuery { Page = 1, Size = 3, UserId = userId, HomeReferenceId = homeReferenceId };
        var devices = new List<Device> { DevicesUtils.Device, DevicesUtils.Device, DevicesUtils.Device };
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevicesWithTiles(homeReferenceId, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(devices);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Data.Count);
    }

    [Fact]
    public async Task NoDevicesFoundReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeReferenceId = Guid.NewGuid();
        var query = new DisplayDevicesQuery { Page = 1, Size = 10, UserId = userId, HomeReferenceId = homeReferenceId };
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevicesWithTiles(homeReferenceId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Device>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task MultipleDevicesRetrievedAndInterpretedSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var homeReferenceId = Guid.NewGuid();
        var query = new DisplayDevicesQuery { Page = 1, Size = 10, UserId = userId, HomeReferenceId = homeReferenceId };
        var devices = new List<Device> { DevicesUtils.Device, DevicesUtils.SwitchDevice };
        _devicesQueryRepositoryMock
            .Setup(repo => repo.GetDevicesWithTiles(homeReferenceId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(devices);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Data.Count);
    }
}
