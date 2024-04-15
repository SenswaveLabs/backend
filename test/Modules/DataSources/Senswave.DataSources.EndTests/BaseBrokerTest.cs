using Senswave.DataSources.EndTests.BrokerTests.PostBroker;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Senswave.DataSources.EndTests;

public class BaseBrokerTest(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePostPath = "api/datasources/brokers/connections";

    protected async Task<string> CreateBroker(bool forAdmin = true)
    {
        //Arrange
        var client = Factory.CreateClient();

        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);

        Random random = new();
        var placeholder = Guid.NewGuid().ToString();

        var request = new PostBrokerRequest()
        {
            Name=placeholder[..29],
            Description="Seed Connection",
            Username="Seed",
            Password=placeholder[..29],
            Url=placeholder,
            ClientName="Seed Connection",
            Port= (short)random.Next(5000, 10000),
            Protocol="tls"
        }.Serialize();

        //Act
        var response = await client.PostAsync(_basePostPath, request);
        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<PostBrokerResponse>(responseContent);

        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(postResponse);
        Assert.NotNull(postResponse!.Id);

        return postResponse!.Id;
    }
}
