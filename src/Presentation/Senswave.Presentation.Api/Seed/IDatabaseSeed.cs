namespace Senswave.Api.Seed;

public interface IDatabaseSeed
{
    int Order { get; }
    Task Seed();
}
