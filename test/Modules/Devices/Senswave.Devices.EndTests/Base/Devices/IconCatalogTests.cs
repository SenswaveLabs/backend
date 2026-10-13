using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Devices;

[Trait("Collection", "EndTest")]
public class IconCatalogTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task CatalogRequiresAuthentication()
    {
        var client = CreateUnauthorizedClient();

        var response = await client.GetAsync($"{Paths.DevicesPath}/icons");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task EveryAdvertisedKeyCanCreateDevice()
    {
        var client = await CreateUser();
        var response = await client.GetAsync($"{Paths.DevicesPath}/icons");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var keys = JsonSerializer.Deserialize<string[]>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(keys);
        Assert.Contains("bulb-outline", keys);
        Assert.Contains("hardware-chip-outline", keys);
        Assert.DoesNotContain("home-outline", keys);
        Assert.DoesNotContain("add-outline", keys);
        Assert.Equal(keys.Length, keys.Distinct(StringComparer.Ordinal).Count());
        var homeId = await PostHome();
        await PutBrokerForHome(await PostBroker(), homeId);

        foreach (var key in keys)
        {
            var request = RequestFactory.CreatePostDevice(homeId: homeId, name: Guid.NewGuid().ToString(), icon: key);
            var created = await client.PostAsync(Paths.DevicesPath, request.Serialize());

            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var id = JsonNode.Parse(await created.Content.ReadAsStringAsync())!["id"]!.GetValue<Guid>();
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
            var saved = await context.Devices.AsNoTracking().SingleAsync(device => device.Id == id);
            Assert.Equal(key, saved.Icon);
        }
    }

    [Theory]
    [InlineData("home-outline")]
    [InlineData("made-up-icon")]
    public async Task CreateRejectsUnsupportedIcon(string icon)
    {
        var client = await CreateUser();
        var homeId = await PostHome();
        await PutBrokerForHome(await PostBroker(), homeId);
        var request = RequestFactory.CreatePostDevice(homeId: homeId, name: Guid.NewGuid().ToString(), icon: icon);

        var response = await client.PostAsync(Paths.DevicesPath, request.Serialize());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("home-outline")]
    [InlineData("made-up-icon")]
    [InlineData("BULB-OUTLINE")]
    public async Task ChangedUnsupportedIconDoesNotChangeDevice(string icon)
    {
        var client = await CreateUser();
        var homeId = await PostHome();
        await PutBrokerForHome(await PostBroker(), homeId);
        var id = await PostDevice(homeId);
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var before = await context.Devices.AsNoTracking().SingleAsync(device => device.Id == id);
        var request = RequestFactory.CreatePatchDevice(name: "Changed device", icon: icon);

        var response = await client.PatchAsync($"{Paths.DevicesPath}/{id}", request.Serialize());
        var after = await context.Devices.AsNoTracking().SingleAsync(device => device.Id == id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before.Icon, after.Icon);
        Assert.Equal(before.Name, after.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("legacy-icon")]
    public async Task PatchPreservesLegacyIconWhenRenamingDevice(string? icon)
    {
        var client = await CreateUser();
        var homeId = await PostHome();
        await PutBrokerForHome(await PostBroker(), homeId);
        var id = await PostDevice(homeId);
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var device = await context.Devices.SingleAsync(device => device.Id == id);
        device.Icon = "legacy-icon";
        await context.SaveChangesAsync();
        var request = new JsonObject { ["name"] = "Changed device", ["icon"] = icon };

        var response = await client.PatchAsync($"{Paths.DevicesPath}/{id}", request.Serialize());
        var saved = await context.Devices.AsNoTracking().SingleAsync(device => device.Id == id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("legacy-icon", saved.Icon);
        Assert.Equal("Changed device", saved.Name);
    }
}