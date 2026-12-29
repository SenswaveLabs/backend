namespace Senswave.Homes.Api.Homes.Shared;

public record HomeDataSourceDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
