namespace Senswave.TestInfrastructure.Fixtures;

public class BaseEnvironmentFixture
{
    public BaseEnvironmentFixture()
    {
        Environment.SetEnvironmentVariable("Seed__Enabled", "false");
        Environment.SetEnvironmentVariable("Smtp__Enabled", "false");
    }
}
