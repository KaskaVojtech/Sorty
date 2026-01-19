namespace SortingAlgorithms.INT;

public sealed class SelectionSortINT : ISort
{
    public string GetName() => "SelectionSort";

    public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        if (array is not int[] a)
            throw new NotSupportedException($"{GetName()} supports only int[]");

        SelectionSortImpl(a, cancellationToken);
        return Task.CompletedTask;
    }

    private static void SelectionSortImpl(int[] a, CancellationToken token)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            token.ThrowIfCancellationRequested();

            int minIdx = i;
            int minVal = a[i];

            for (int j = i + 1; j < n; j++)
            {
                if ((j & 0x3FFF) == 0) token.ThrowIfCancellationRequested();

                if (a[j] < minVal)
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