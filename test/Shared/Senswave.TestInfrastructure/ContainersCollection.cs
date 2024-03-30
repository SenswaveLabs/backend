using Xunit;

namespace Senswave.TestInfrastructure;

[CollectionDefinition("Integration containers collection")]
public class ContainersCollection : ICollectionFixture<TestApiFactory>
{
}