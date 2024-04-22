namespace Senswave.Abstractions.Contexts;

public interface IRequestContext
{
    string UserId { get; }
    Guid SessionUserId { get; }
}
