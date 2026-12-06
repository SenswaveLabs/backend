using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json.Nodes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class IconCatalogTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly (string Key, string LabelKey)[] ExpectedIcons =
    [
        ("home-outline", "icons.homes.home-outline"),
        ("home", "icons.homes.home"),
        ("business-outline", "icons.homes.business-outline"),
        ("building", "icons.homes.building"),
        ("building-2", "icons.homes.building-2"),
        ("factory", "icons.homes.factory"),
        ("warehouse", "icons.homes.warehouse"),
        ("castle", "icons.homes.castle"),
        ("hotel", "icons.homes.hotel"),
        ("storefront-outline", "icons.homes.storefront-outline"),
        ("store", "icons.homes.store"),
        ("location-outline", "icons.homes.location-outline"),
        ("map-pin", "icons.homes.map-pin"),
        ("pin-outline", "icons.homes.pin-outline"),
        ("map-outline", "icons.homes.map-outline"),
        ("people-outline", "icons.homes.people-outline"),
        ("heart-outline", "icons.homes.heart-outline"),
        ("leaf-outline", "icons.homes.leaf-outline"),
        ("trees", "icons.homes.trees"),
        ("sunny-outline", "icons.homes.sunny-outline"),
        ("sun", "icons.homes.sun"),
        ("globe-outline", "icons.homes.globe-outline")
    ];

    [Fact]
    public async Task CatalogRequiresAuthentication()
    {
        var client = CreateUnauthorizedClient();

        var response = await client.GetAsync($"{Paths.HomesPath}/icons");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task EveryAdvertisedKeyCanCreateHome()
    {
        var client = await CreateUser();
        var response = await client.GetAsync($"{Paths.HomesPath}/icons");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var icons = AssertCanonicalCatalog(await response.Content.ReadAsStringAsync());

        foreach (var icon in icons)
        {
            var key = icon!["key"]!.GetValue<string>();
            var request = RequestFactory.CreatePostHome(name: Guid.NewGuid().ToString(), icon: key);
            var created = await client.PostAsync(Paths.HomesPath, request.Serialize());

            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var id = JsonNode.Parse(await created.Content.ReadAsStringAsync())!["id"]!.GetValue<Guid>();
            var saved = await client.GetAsync($"{Paths.HomesPath}/{id}");
            saved.EnsureSuccessStatusCode();
            Assert.Equal(key, JsonNode.Parse(await saved.Content.ReadAsStringAsync())!["icon"]!.GetValue<string>());
        }
    }

    [Theory]
    [InlineData("bulb-outline")]
    [InlineData("made-up-icon")]
    [InlineData("HOME-OUTLINE")]
    [InlineData("")]
    public async Task CreateRejectsUnsupportedIcon(string icon)
    {
        var client = await CreateUser();
        var request = RequestFactory.CreatePostHome(name: Guid.NewGuid().ToString(), icon: icon);

        var response = await client.PostAsync(Paths.HomesPath, request.Serialize());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("bulb-outline")]
    [InlineData("made-up-icon")]
    [InlineData("HOME-OUTLINE")]
    public async Task ChangedUnsupportedIconDoesNotChangeHome(string icon)
    {
        var client = await CreateUser();
        var id = await PostHome();
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        var before = await context.Homes.AsNoTracking().SingleAsync(home => home.Id == id);
        var request = RequestFactory.CreatePatchHome(name: "Changed home", icon: icon);

        var response = await client.PatchAsync($"{Paths.HomesPath}/{id}", request.Serialize());
        var after = await context.Homes.AsNoTracking().SingleAsync(home => home.Id == id);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before.Icon, after.Icon);
        Assert.Equal(before.Name, after.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("legacy-icon")]
    public async Task PatchPreservesLegacyIconWhenRenamingHome(string? icon)
    {
        var client = await CreateUser();
        var id = await PostHome();
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        var home = await context.Homes.SingleAsync(home => home.Id == id);
        home.Icon = "legacy-icon";
        await context.SaveChangesAsync();
        var updatedName = $"Changed {Guid.NewGuid():N}";
        var request = new JsonObject { ["name"] = updatedName, ["icon"] = icon };

        var response = await client.PatchAsync($"{Paths.HomesPath}/{id}", request.Serialize());
        var saved = await context.Homes.AsNoTracking().SingleAsync(home => home.Id == id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("legacy-icon", saved.Icon);
        Assert.Equal(updatedName, saved.Name);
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
