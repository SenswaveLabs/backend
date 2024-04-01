using Senswave.TestInfrastructure.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Senswave.TestInfrastructure;

public class BaseEndToEndTest : IClassFixture<TestApiFactory>
{
    protected readonly HttpMessageHandler _handler;

    protected BaseEndToEndTest(TestApiFactory factory)
    {
        _handler = factory.Server.CreateHandler();
    }

    protected async Task AuthorizeClientAsAdmin(HttpClient client)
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
}
