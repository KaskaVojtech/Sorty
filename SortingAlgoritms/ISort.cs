namespace SortingAlgorithms;

public interface ISort
{
    Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default);

    String GetName();
}