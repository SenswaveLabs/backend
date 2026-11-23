namespace Senswave.Integration.Homes.AccessibleHomes;

public record AccessibleRoom
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public record AccessibleHome
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public IReadOnlyCollection<AccessibleRoom> Rooms { get; init; } = [];
    public bool IsOwner { get; init; }
    public bool CanManage { get; init; }
}

public record AccessibleHomesResponse
{
    public IReadOnlyCollection<AccessibleHome> Items { get; init; } = [];
}
