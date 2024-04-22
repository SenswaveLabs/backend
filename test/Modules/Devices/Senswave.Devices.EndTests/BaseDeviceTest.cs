using Senswave.Devices.EndTests.Models;

namespace Senswave.DataSources.EndTests;

public class BaseDeviceTest(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePostPath = "api/datasources/brokers";
    protected const string _homesBasePath = "api/homes/homes";

    protected async Task<Guid> EnsureUserHasHome(bool forAdmin = true)
    {
        //Arrange
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        // Act
        var response = await client.GetAsync($"{_homesBasePath}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        
        var homes = JsonSerializer.Deserialize<IList<HomeDto>>(responseContent) ?? [];
        Assert.True(homes.Count > 0);

        return homes[0].Id;
    }
    protected async Task<string> CreateDevice(bool forAdmin = true)
    {
        //Arrange
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        // todo: implement

        return string.Empty;
    }
}
