using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class IconCatalogTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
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
        var keys = JsonSerializer.Deserialize<string[]>(await response.Content.ReadAsStringAsync());
        Assert.NotNull(keys);
        Assert.Contains("home-outline", keys);
        Assert.Contains("home", keys);
        Assert.DoesNotContain("bulb-outline", keys);
        Assert.DoesNotContain("add-outline", keys);
        Assert.Equal(keys.Length, keys.Distinct(StringComparer.Ordinal).Count());

        foreach (var key in keys)
        {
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
}