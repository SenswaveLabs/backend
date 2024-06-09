using Xunit;

namespace Senswave.TestInfrastructure.TestEnvironments.Base;

[CollectionDefinition("Base E2E Tests Collection")]
public class BaseTestCollection : ICollectionFixture<BaseTestEnvironment>
{
}