namespace Senswave.Abstractions.Queries;

public interface IPagedQuery<TResult> : IQuery<TResult>
{
    public int Page { get; }
    public int Size { get; }
}
