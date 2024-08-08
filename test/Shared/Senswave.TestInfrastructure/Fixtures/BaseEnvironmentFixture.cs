namespace Senswave.TestInfrastructure.Fixtures;

public class BaseEnvironmentFixture
{
    public BaseEnvironmentFixture()
    {
        Environment.SetEnvironmentVariable("Seed__Enabled", "false");
        Environment.SetEnvironmentVariable("Smtp__Enabled", "false");
        #if DEBUG
        Environment.SetEnvironmentVariable("TESTCONTAINERS_REUSE_ENABLE", "true");
        #endif
    }
}
