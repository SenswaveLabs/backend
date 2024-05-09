using Senswave.TestInfrastructure.Models;
using System.Net;
using System.Text.Json;

namespace Senswave.LiveUpdates.EndTests;

public abstract class BaseLiveUpdateTest(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    public async Task<Guid> GetAdminHomeId()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"api/homes/homes");
        var responseContent = await response.Content.ReadAsStringAsync();
        var homes = JsonSerializer.Deserialize<IList<IdResponse>>(responseContent) ?? [];

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.True(homes.Count > 0);

        return homes.First().Id;
    }
}

