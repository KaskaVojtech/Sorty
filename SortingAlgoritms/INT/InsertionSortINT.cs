namespace SortingAlgorithms.INT;

public sealed class InsertionSortINT : ISort
{
    public string GetName() => "InsertionSort";

    public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        if (array is not int[] a)
            throw new NotSupportedException($"{GetName()} supports only int[]");

        InsertionSortImpl(a, cancellationToken);
        return Task.CompletedTask;
    }

    private static void InsertionSortImpl(int[] a, CancellationToken token)
    {
        for (int i = 1; i < a.Length; i++)
        {
            token.ThrowIfCancellationRequested();

            int key = a[i];
            int j = i - 1;
            
            while (j >= 0 && a[j] > key)
            {
                if ((j & 0x3FFF) == 0) token.ThrowIfCancellationRequested();

                a[j + 1] = a[j];
                j--;
            }

            a[j + 1] = key;
        }
    }
}
