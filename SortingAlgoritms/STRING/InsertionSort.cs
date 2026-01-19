namespace SortingAlgorithms.STRING;

public sealed class InsertionSortSTRING : ISort
{
    public string GetName() => "InsertionSort (string)";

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

        InsertionSortImpl(a, stringComparer, cancellationToken);
        return Task.CompletedTask;
    }

    private static void InsertionSortImpl(
        string[] a,
        IComparer<string> comparer,
        CancellationToken token)
    {
        for (int i = 1; i < a.Length; i++)
        {
            token.ThrowIfCancellationRequested();

            string key = a[i];
            int j = i - 1;

            while (j >= 0 && comparer.Compare(a[j], key) > 0)
            {
                if ((j & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                a[j + 1] = a[j];
                j--;
            }

            a[j + 1] = key;
        }
    }
}