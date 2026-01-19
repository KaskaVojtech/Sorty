namespace SortingAlgorithms.STRING;

public sealed class BubbleSortSTRING : ISort
{
    public string GetName() => "BubbleSort (string)";

    public Task SortAsync<T>(
        T[] array,
        IComparer<T>? comparer = null,
        CancellationToken cancellationToken = default)
    {
        if (array is null)
            throw new ArgumentNullException(nameof(array));

        if (array is not string[] a)
            throw new NotSupportedException($"{GetName()} supports only string[]");

        IComparer<string> stringComparer =
            comparer is IComparer<string> sc
                ? sc
                : StringComparer.CurrentCulture;

        BubbleSortImpl(a, stringComparer, cancellationToken);
        return Task.CompletedTask;
    }

    private static void BubbleSortImpl(
        string[] a,
        IComparer<string> comparer,
        CancellationToken token)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            token.ThrowIfCancellationRequested();

            bool swapped = false;
            for (int j = 0; j < a.Length - 1 - i; j++)
            {
                if ((j & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                if (comparer.Compare(a[j], a[j + 1]) > 0)
                {
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
                    swapped = true;
                }
            }

            if (!swapped)
                break;
        }
    }
}
