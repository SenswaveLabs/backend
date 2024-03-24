namespace Senswave.Abstractions.Queries;

public interface IPagedQuery<TResult> : IQuery<TResult>
{
    int Page { get; }
    int Size { get; }
}
