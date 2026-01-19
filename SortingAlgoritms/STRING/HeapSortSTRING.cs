namespace SortingAlgorithms.STRING;

public sealed class HeapSortSTRING : ISort
    {
        public string GetName() => "HeapSort (string)";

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

            HeapSortImpl(a, stringComparer, cancellationToken);
            return Task.CompletedTask;
        }

        private static void HeapSortImpl(
            string[] a,
            IComparer<string> comparer,
            CancellationToken token)
        {
            int n = a.Length;
            if (n <= 1) return;

            for (int i = (n / 2) - 1; i >= 0; i--)
            {
                if ((i & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                SiftDown(a, i, n, comparer, token);
            }

            for (int end = n - 1; end > 0; end--)
            {
                token.ThrowIfCancellationRequested();

                (a[0], a[end]) = (a[end], a[0]);

                SiftDown(a, 0, end, comparer, token);
            }
        }

        private static void SiftDown(
            string[] a,
            int root,
            int count,
            IComparer<string> comparer,
            CancellationToken token)
        {
            while (true)
            {
                int left = (root * 2) + 1;
                if (left >= count)
                    return;

                int right = left + 1;

                int child = left;
                if (right < count && comparer.Compare(a[right], a[left]) > 0)
                    child = right;

                if (comparer.Compare(a[root], a[child]) >= 0)
                    return;

                (a[root], a[child]) = (a[child], a[root]);
                root = child;

                if ((root & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();
            }
        }
    }
