using Xunit;

namespace Senswave.TestInfrastructure.TestEnvironments.Mqtt;

[CollectionDefinition("Mqtt E2E Tests Collection")]
public class MqttTestCollection : ICollectionFixture<MqttTestEnvironment>
{
}