namespace Senswave.Presentation.Api.EndTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class EnvironmentCollection : ICollectionFixture<EnvironmentFixture>
{
    public const string Name = "Environment tests";
}
