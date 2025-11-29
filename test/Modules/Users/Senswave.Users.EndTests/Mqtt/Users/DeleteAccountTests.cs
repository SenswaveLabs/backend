using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.Users.EndTests.Mqtt.Users;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeleteAccountTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    public async Task DeleteAccountStopsBrokerConnection()
    {
        // Arrange
        var user = await CreateAndAuthenticateUser();
        // Act
        var deleteResult = await SendCommandAsync(new Senswave.Users.Application.Users.DeleteAccount.DeleteAccountCommand
        {
            UserId = user.UserId
        });
        // Assert
        Assert.True(deleteResult.IsSuccess, "Account deletion should be successful.");
        // Try to publish a message after account deletion
        var publishResult = await TryPublishMqttMessage(user);
        Assert.False(publishResult, "MQTT publish should fail after account deletion.");
    }
}
