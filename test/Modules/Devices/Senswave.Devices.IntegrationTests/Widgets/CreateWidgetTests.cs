using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.IntegrationTests.Widgets;

public class CreateWidgetTests
{
    //TODO: Simplified test 

    //[Fact]
    //public async Task OnlyOneWidgetWithTheSameName()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var home = await PostHomeWithBroker();
    //    var device = await PostDevice(home);
    //    var operation = await PostBooleanOperation(deviceId);

    //    var request = CreateRequest(dashboard, operation);

    //    // Act
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());
    //    var wrongResponse = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    //    Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    //}
}
