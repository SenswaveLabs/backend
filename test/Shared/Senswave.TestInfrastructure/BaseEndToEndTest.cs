using Senswave.TestInfrastructure.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Senswave.TestInfrastructure;

public class BaseEndToEndTest(TestApiFactory factory) : IClassFixture<TestApiFactory>
{
    protected TestApiFactory Factory => factory;
    protected readonly HttpMessageHandler _handler = factory.Server.CreateHandler();

    protected static async Task AuthorizeClientAsAdmin(HttpClient client)
    {
        //Arrange
        var loginRequest = new
        {
            Email = "admin@gmail.com",
            Password = "Admin123!"
        };

        //Act
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

        //Assert
        Assert.True(response.IsSuccessStatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var token = JsonSerializer.Deserialize<AuthResponse>(responseContent) ?? new();

        Assert.NotEmpty(token.AccessToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    protected static async Task AuthorizeClientAsUser(HttpClient client)
    {
        //Arrange
        var loginRequest = new
        {
            Email = "user@gmail.com",
            Password = "User123!"
        };

        //Act
        var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

        //Assert
        Assert.True(response.IsSuccessStatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var token = JsonSerializer.Deserialize<AuthResponse>(responseContent) ?? new();

        Assert.NotEmpty(token.AccessToken);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }
}
