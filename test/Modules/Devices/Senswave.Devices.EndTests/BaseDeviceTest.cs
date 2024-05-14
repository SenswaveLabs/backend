using Senswave.Devices.EndTests.Models;

namespace Senswave.Devices.EndTests;

public class BaseDeviceTest(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _homesBasePath = "api/homes/homes";
    private const string _devicesBasePath = "api/devices";
    private const string _deviceDashboardBasePath = "api/devices/dashboards";
    private const string _operationBasePath = "api/operations";
    
    protected async Task<Guid> EnsureUserHasOperation(bool forAdmin = true)
    {
        // Arrange
        var client = Factory.CreateClient();
        
        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var homeId = await EnsureUserHasHome(forAdmin);
        
        // Act
        var path = $"{_operationBasePath}/home/{homeId}";
        var response = await client.GetAsync(path);
        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<IList<IdDto>>(content);
        
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(data);

        return data.First().Id;
    }
    
    protected async Task<Guid> EnsureUserHasWidget(bool forAdmin=true)
    {
        // Arrange
        var client = Factory.CreateClient();
        
        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var dashboardId = await EnsureUserHasDashboard(forAdmin);
        
        // Act
        var path = $"{_deviceDashboardBasePath}/{dashboardId}";
        var response = await client.GetAsync(path);
        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<DashboardTestDto>(content);
        
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(data);
        List<WidgetTestDto> widgets = data.Widgets;
        Assert.NotNull(widgets);
        Assert.NotEmpty(widgets);

        return widgets.First().Id;
    }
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

        var homes = JsonSerializer.Deserialize<IList<IdDto>>(responseContent) ?? [];
        Assert.True(homes.Count > 0);

        return homes[0].Id;
    }
    protected async Task<Guid> EnsureUserHasDevice(bool forAdmin = true)
    {
        //Arrange
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var home = await EnsureUserHasHome(forAdmin);

        // Act
        var response = await client.GetAsync($"{_devicesBasePath}?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<IList<IdDto>>(responseContent) ?? [];
        Assert.True(items.Count > 0);
        
        foreach (var idDto in items)
        {
            if (await EnsureDeviceHasDashboard(forAdmin, idDto.Id))
                return idDto.Id;
        }
        
        Assert.Equal(1, 0);
        return Guid.NewGuid();
    }

    protected async Task<Guid> EnsureUserHasDashboard(bool forAdmin = true)
    {
        //Arrange
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var device = await EnsureUserHasDevice(forAdmin);

        // Act
       
        var response = await client.GetAsync($"{_deviceDashboardBasePath}?deviceId={device}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<IList<IdDto>>(responseContent) ?? [];
        Assert.True(items.Count > 0);

        return items.First().Id;
    }
    
    private async Task<bool> EnsureDeviceHasDashboard(bool forAdmin, Guid deviceId)
    {
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{_deviceDashboardBasePath}?deviceId={deviceId}");
        if (response.StatusCode == HttpStatusCode.OK)
            return true;

        return false;
    }
    
    protected  string RandomString(int length)
    {
        Random random = new Random();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
