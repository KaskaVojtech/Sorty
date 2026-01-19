namespace SortingAlgorithms.INT;

public sealed class BubbleSortINT : ISort
{
    public string GetName() => "BubbleSort";

    public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        
        if (array is not int[] a)
            throw new NotSupportedException($"{GetName()} supports only int[]");

        comparer ??= Comparer<T>.Default; 
        BubbleSortImpl(a, cancellationToken);
        return Task.CompletedTask;
    }

    private static void BubbleSortImpl(int[] a, CancellationToken token)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            token.ThrowIfCancellationRequested();

            bool swapped = false;
            for (int j = 0; j < a.Length - 1 - i; j++)
            {
                if ((j & 0x3FFF) == 0) token.ThrowIfCancellationRequested();

                if (a[j] > a[j + 1])
                {
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
                    swapped = true;
                }
            }

            if (!swapped) break;
        }
    }
}
