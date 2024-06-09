namespace Senswave.TestInfrastructure.TestEnvironments.Base;

public class BaseEnvironmentFixture : IDisposable
{
    public BaseEnvironmentFixture()
    {
        Environment.SetEnvironmentVariable("Seed__Enabled", "false");
        Environment.SetEnvironmentVariable("Smtp__Enabled", "false");
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
