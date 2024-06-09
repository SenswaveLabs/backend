namespace Senswave.Api.Seed.Configuration;

public class SeedConfiguration
{
    public const string SectionName = "Seed";

    public bool Enabled { get; set; }

    public SeedUserConfiguration User { get; set; }
    public SeedUserConfiguration Admin { get; set; }
}
