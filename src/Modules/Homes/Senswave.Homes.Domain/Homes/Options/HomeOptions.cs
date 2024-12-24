namespace Senswave.Homes.Domain.Homes.Options;

public class HomeOptions
{
    public const string SectionName = "Modules:Homes";

    public LimitsOptions Limits { get; set; } = new();
}
