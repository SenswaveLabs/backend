using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using System.Reflection;

namespace Senswave.ArchitectureTests;

[Trait("Collection", "ArchitectureTests")]
public class MetricsSwitchesTests
{
    [Fact]
    public void EveryModuleMeterHasASwitchThatIsOnByDefault()
    {
        // Arrange
        var meters = typeof(SenswaveMeters)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .Order();

        // Act
        var exported = new OpenTelemetryMetricsOptions().SenswaveMeterNames().Order();

        // Assert
        Assert.Equal(meters, exported);
    }

    [Fact]
    public void MassTransitMetersAreOffByDefault()
    {
        // Act
        var options = new OpenTelemetryMetricsOptions();

        // Assert
        Assert.False(options.MassTransit);
    }
}
