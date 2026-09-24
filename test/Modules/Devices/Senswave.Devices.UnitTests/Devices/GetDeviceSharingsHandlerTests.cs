using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Enums;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Homes.HomeUsers;
using Senswave.Integration.User;

namespace Senswave.Devices.UnitTests.Devices;

[Trait("Collection", "UnitTests")]
public sealed class GetDeviceSharingsHandlerTests
{
    private readonly Mock<IDeviceAccessService> accessService = new();
    private readonly Mock<IDeviceSharingQueryRepository> repository = new();
    private readonly Mock<IRequestClient<EmailRequest>> userClient = new();
    private readonly Mock<IRequestClient<HomeUsersRequest>> homeUsersClient = new();

    [Fact]
    public async Task Handle_OwnerWithNoOtherHomeMembers_ReturnsEmptyList()
    {
        var (query, homeId) = SetupOwnedDevice();
        SetupHomeUsers(homeId, []);

        var result = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
        userClient.Verify(client => client.GetResponse<EmailResponse>(
            It.IsAny<EmailRequest>(), It.IsAny<CancellationToken>(), default), Times.Never);
        repository.Verify(item => item.GetSharingsByDeviceId(
            It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OwnerWithHomeMember_ReturnsEffectiveAccess()
    {
        var (query, homeId) = SetupOwnedDevice();
        var memberId = Guid.NewGuid();
        SetupHomeUsers(homeId, [new HomeUsersResponse.HomeUser
        {
            UserId = memberId,
            HomeSharingType = "Display"
        }]);

        var emailResponse = new Mock<Response<EmailResponse>>();
        emailResponse.Setup(response => response.Message).Returns(new EmailResponse
        {
            UserEmails = new Dictionary<Guid, string> { [memberId] = "member@example.test" }
        });
        userClient.Setup(client => client.GetResponse<EmailResponse>(
            It.IsAny<EmailRequest>(), It.IsAny<CancellationToken>(), default)).ReturnsAsync(emailResponse.Object);
        repository.Setup(item => item.GetSharingsByDeviceId(query.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var result = await CreateHandler().Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var sharing = Assert.Single(result.Data);
        Assert.Null(sharing.SharingId);
        Assert.Equal("member@example.test", sharing.FriendEmail);
        Assert.Equal(DeviceSharingType.Action, sharing.SharingType);
    }

    private (GetDeviceSharingsQuery Query, Guid HomeId) SetupOwnedDevice()
    {
        var query = new GetDeviceSharingsQuery { UserId = Guid.NewGuid(), DeviceId = Guid.NewGuid() };
        var homeId = Guid.NewGuid();

        accessService.Setup(service => service.IsOwner(query.UserId, query.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        repository.Setup(item => item.GetDevice(query.DeviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Device { HomeReference = new HomeReference { HomeId = homeId } });

        return (query, homeId);
    }

    private void SetupHomeUsers(Guid homeId, List<HomeUsersResponse.HomeUser> users)
    {
        var response = new Mock<Response<HomeUsersResponse>>();
        response.Setup(item => item.Message).Returns(new HomeUsersResponse { Users = users });
        homeUsersClient.Setup(client => client.GetResponse<HomeUsersResponse>(
            It.Is<HomeUsersRequest>(request => request.HomeId == homeId),
            It.IsAny<CancellationToken>(), default)).ReturnsAsync(response.Object);
    }

    private GetDeviceSharingsHandler CreateHandler() => new(
        accessService.Object,
        repository.Object,
        userClient.Object,
        homeUsersClient.Object,
        Mock.Of<ILogger<GetDeviceSharingsHandler>>());
}
