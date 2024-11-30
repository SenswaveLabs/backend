namespace Senswave.Abstractions.Contexts;

public interface IRequestContext
{
    //TODO: Remove
    string UserId { get; }
    Guid SessionUserId { get; }
}
