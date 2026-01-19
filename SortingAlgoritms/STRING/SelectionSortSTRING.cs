namespace SortingAlgorithms.STRING;

public sealed class SelectionSortSTRING : ISort
{
    public string GetName() => "SelectionSort (string)";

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

        SelectionSortImpl(a, stringComparer, cancellationToken);
        return Task.CompletedTask;
    }

    private static void SelectionSortImpl(
        string[] a,
        IComparer<string> comparer,
        CancellationToken token)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            token.ThrowIfCancellationRequested();

            int minIdx = i;
            string minVal = a[i];

            for (int j = i + 1; j < n; j++)
            {
                if ((j & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                if (comparer.Compare(a[j], minVal) < 0)
                {
                    minVal = a[j];
                    minIdx = j;
                }
            }

            if (minIdx != i)
                (a[i], a[minIdx]) = (a[minIdx], a[i]);
        }
    }
}