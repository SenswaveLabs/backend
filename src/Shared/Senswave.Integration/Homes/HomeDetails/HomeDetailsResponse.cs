namespace Senswave.Integration.Homes.HomeDetails;

public record HomeDetailsRoom
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public record HomeDetails
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public IReadOnlyCollection<HomeDetailsRoom> Rooms { get; init; } = [];
}

public record HomeDetailsResponse
{
    /// <summary>The home, or null when it does not exist.</summary>
    public HomeDetails? Home { get; init; }
}
