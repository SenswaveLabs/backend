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
    private static readonly (string Key, string LabelKey)[] ExpectedIcons =
    [
        ("bulb-outline", "icons.devices.bulb-outline"),
        ("thermometer-outline", "icons.devices.thermometer-outline"),
        ("lock-closed-outline", "icons.devices.lock-closed-outline"),
        ("lock-outline", "icons.devices.lock-outline"),
        ("key-outline", "icons.devices.key-outline"),
        ("camera-outline", "icons.devices.camera-outline"),
        ("shield", "icons.devices.shield"),
        ("power-outline", "icons.devices.power-outline"),
        ("plug-outline", "icons.devices.plug-outline"),
        ("zap-outline", "icons.devices.zap-outline"),
        ("fan-outline", "icons.devices.fan-outline"),
        ("hardware-chip-outline", "icons.devices.hardware-chip-outline"),
        ("cpu-outline", "icons.devices.cpu-outline"),
        ("wifi-outline", "icons.devices.wifi-outline"),
        ("radio-outline", "icons.devices.radio-outline"),
        ("phone-portrait-outline", "icons.devices.phone-portrait-outline"),
        ("laptop-outline", "icons.devices.laptop-outline"),
        ("laptop", "icons.devices.laptop"),
        ("desktop-outline", "icons.devices.desktop-outline"),
        ("tv-outline", "icons.devices.tv-outline"),
        ("server-outline", "icons.devices.server-outline"),
        ("server", "icons.devices.server"),
        ("cloud", "icons.devices.cloud"),
        ("battery-charging-outline", "icons.devices.battery-charging-outline"),
        ("battery", "icons.devices.battery"),
        ("alarm-outline", "icons.devices.alarm-outline"),
        ("mic-outline", "icons.devices.mic-outline"),
        ("finger-print-outline", "icons.devices.finger-print-outline"),
        ("water-outline", "icons.devices.water-outline"),
        ("droplet-outline", "icons.devices.droplet-outline"),
        ("leaf-outline", "icons.devices.leaf-outline"),
        ("snow-outline", "icons.devices.snow-outline"),
        ("flame-outline", "icons.devices.flame-outline"),
        ("gauge", "icons.devices.gauge"),
        ("box", "icons.devices.box"),
        ("wrench", "icons.devices.wrench")
    ];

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
        var icons = AssertCanonicalCatalog(await response.Content.ReadAsStringAsync());
        var homeId = await PostHome();
        await PutBrokerForHome(await PostBroker(), homeId);

        foreach (var icon in icons)
        {
            var key = icon!["key"]!.GetValue<string>();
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
    [InlineData("BULB-OUTLINE")]
    [InlineData("")]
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

    private static JsonArray AssertCanonicalCatalog(string json)
    {
        var icons = Assert.IsType<JsonArray>(JsonNode.Parse(json));
        Assert.Equal(ExpectedIcons.Length, icons.Count);
        var keys = new string[icons.Count];

        for (var index = 0; index < icons.Count; index++)
        {
            var icon = Assert.IsType<JsonObject>(icons[index]);
            Assert.Equal(2, icon.Count);
            Assert.Equal(new[] { "key", "labelKey" }, icon.Select(property => property.Key).OrderBy(key => key, StringComparer.Ordinal));
            keys[index] = icon["key"]!.GetValue<string>();
            Assert.Equal(ExpectedIcons[index].Key, keys[index]);
            Assert.Equal(ExpectedIcons[index].LabelKey, icon["labelKey"]!.GetValue<string>());
        }

        Assert.Equal(icons.Count, keys.Distinct(StringComparer.Ordinal).Count());

        return icons;
    }
}
