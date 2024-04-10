using System.Net;
using System.Text.Json;
using Newtonsoft.Json;
using Senswave.DataSources.Application.Contracts;
using Senswave.DataSources.EndTests.Models;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using Xunit;

namespace Senswave.DataSources.EndTests.Tests;

[Collection("Sequential")]
public class DeleteBrokerConnection(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePath = "api/datasources/brokers/connections";
    
    
    [Fact]
    public async Task UserCanDeleteBrokerConnection()
    {
        // Arrange
        ArrangeTestEnv();
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
        var response = await client.GetAsync(_basePath);
        var content = await response.Content.ReadAsStringAsync();
        IEnumerable<BrokerConnectionListItemDto> broker = JsonConvert.DeserializeObject<IEnumerable<BrokerConnectionListItemDto>>(content);        
        
        // Assume that there is one added broker (this one added above)
        var id = broker.First().Id;
        
        // Act
        response = await client.DeleteAsync($"{_basePath}/{id}");

        var getResponse = await client.GetAsync(_basePath);
             
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
    
    [Fact]
    public async Task DeleteNotExistingObj()
    {
        // Arrange
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = Guid.NewGuid();
        
        // Act
        var response = await client.DeleteAsync($"{_basePath}/{id}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    
    [Fact]
    public async Task AuthorizedNotProvided()
    {
        // Arrange
        var client = factory.CreateClient();

        var guid = Guid.NewGuid(); 

        // Act
        var response = await client.DeleteAsync($"{_basePath}/{guid}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    private async void ArrangeTestEnv()
    {
        var client = factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        Random random = new Random();
        String placeholder = Guid.NewGuid().ToString();
        
        var request = new PostBrokerRequest()
        {
            Name=placeholder,
            Description="Seed Connection",
            Username="Seed",
            Password=placeholder,
            Url=placeholder,
            ClientName="Seed Connection",
            Port= (short) random.Next(5000, 10000),
            Protocol="tls"
        }.Serialize();
        
        // Assumed that it is working
        await client.PostAsync(_basePath, request);
    }
    
    
    
}