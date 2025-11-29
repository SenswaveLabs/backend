using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Common;
using System.Net;
using System.Text.Json;

namespace Senswave.TestInfrastructure.Extensions;

public static class HomeHttpClientExtensions
{
    public static async Task<Guid> PostHome(this HttpClient client, int longitude = 1, int latitude = 1)
    {
        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString()[..29],
            icon: "default-icon",
            latitude: latitude,
            longitude: longitude)
            .Serialize();

        var response = await client.PostAsync(Paths.HomesPath, request);

        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);

        return postResponse!.Id;
    }

    public static async Task<Guid> PostRoom(this HttpClient client, Guid homeId, string name)
    {
        var request = RequestFactory.CreatePostRoom(name: name)
            .Serialize();

        var response = await client.PostAsync(Paths.RoomsPath(homeId), request);
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<IdResponse>(responseContent);

        return postResponse!.Id;
    }

    public static async Task<Guid> PutBrokerForHome(this HttpClient client, Guid brokerId, Guid homeId)
    {
        var request = RequestFactory.CreatePutHomeBroker(brokerId: brokerId)
            .Serialize();

        var response = await client.PutAsync($"{Paths.HomesPath}/{homeId}/datasource", request);
        response.EnsureSuccessStatusCode();

        return homeId;
    }
}
