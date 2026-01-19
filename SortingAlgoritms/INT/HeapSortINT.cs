namespace SortingAlgorithms.INT;


        public sealed class HeapSortINT : ISort
    {
        public string GetName() => "HeapSort";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not int[] a)
                throw new NotSupportedException($"{GetName()} supports only int[]");

            HeapSortImpl(a, cancellationToken);
            return Task.CompletedTask;
        }

        private static void HeapSortImpl(int[] a, CancellationToken token)
        {
            int n = a.Length;
            if (n <= 1) return;

            for (int i = (n / 2) - 1; i >= 0; i--)
            {
                if ((i & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
                SiftDown(a, i, n, token);
            }

            for (int end = n - 1; end > 0; end--)
            {
                token.ThrowIfCancellationRequested();

                (a[0], a[end]) = (a[end], a[0]);

                SiftDown(a, 0, end, token);
            }
        }
        
        private static void SiftDown(int[] a, int root, int count, CancellationToken token)
        {
            while (true)
            {
                int left = (root * 2) + 1;
                if (left >= count) return;

                int right = left + 1;

                int child = left;
                if (right < count && a[right] > a[left])
                    child = right;

                if (a[root] >= a[child])
                    return;

                (a[root], a[child]) = (a[child], a[root]);
                root = child;

                if ((root & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
            }
        }
    }
