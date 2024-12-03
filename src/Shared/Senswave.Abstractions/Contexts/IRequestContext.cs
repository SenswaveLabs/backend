namespace Senswave.Abstractions.Contexts;

public interface IRequestContext
{
    Guid SessionUserId { get; }
}
