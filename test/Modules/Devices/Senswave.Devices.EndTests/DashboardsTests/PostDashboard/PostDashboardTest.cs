using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.DashboardsTests.PostDashboard;

[Collection("Sequential")]
public class PostDashboardTest(TestApiFactory factory): BaseDeviceTest(factory)
{

    private const string _basePath = "api/devices/dashboards";
    private static Random _random = new Random();
    
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = factory.CreateClient();
        var request = new PostDashboardTestDto().Serialize();
        
        // Act
        var response = await admin.PostAsync(_basePath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotCreateDashboardToNotHisDevice()
    {
        // Arrange
        var malicious = factory.CreateClient();
        await AuthorizeClientAsUser(malicious);

        var adminDevice = await EnsureUserHasDevice(forAdmin: true);
        string name = Guid.NewGuid().ToString().Substring(1, 20);
        var request = CreateRequest(adminDevice, name, 4).Serialize();
        
        // Act
        var response = await malicious.PostAsync(_basePath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateDashboard()
    {   
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);

        var adminDevice = await EnsureUserHasDevice(forAdmin: true);
        string name = Guid.NewGuid().ToString().Substring(1, 20);
        var request = CreateRequest(adminDevice, name, 4).Serialize();
        
        // Act
        var response = await admin.PostAsync(_basePath, request);
        
        // Arrange
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ValdidationWorking()
    {
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);

        var adminDevice = await EnsureUserHasDevice(forAdmin: true);

        string name = RandomString(99);
        var tooLongName = CreateRequest(adminDevice, name + "123", 4).Serialize();
        var columnOutOfRange = CreateRequest(adminDevice, name, 7).Serialize();
        var correctRequest = CreateRequest(adminDevice, name, 5).Serialize();
        var dashboardAlreadyCreated = CreateRequest(adminDevice, name, 1).Serialize();
        
        // Act
        var wrongResponse1 = await admin.PostAsync(_basePath, tooLongName);
        var wrongResponse2 = await admin.PostAsync(_basePath, columnOutOfRange);
        var createdResponse = await admin.PostAsync(_basePath, correctRequest);
        var wrongResponse3 = await admin.PostAsync(_basePath, dashboardAlreadyCreated);
        
        // Arrange
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse3.StatusCode);
    }

    
    private static string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[_random.Next(s.Length)]).ToArray());
    }

    private PostDashboardTestDto CreateRequest(Guid deviceId, string name, int columns)
    {
        return new PostDashboardTestDto
        {
            DeviceId = deviceId,
            Name = name,
            Columns = columns,
            Icon = "print-outline"
        };
    }
}