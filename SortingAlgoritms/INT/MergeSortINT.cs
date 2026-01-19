namespace SortingAlgorithms.INT;

public sealed class MergeSortINT : ISort
    {
        public string GetName() => "MergeSort";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not int[] a)
                throw new NotSupportedException($"{GetName()} supports only int[]");

            if (a.Length <= 1)
                return Task.CompletedTask;

            var buffer = new int[a.Length];
            MergeSortImpl(a, buffer, 0, a.Length - 1, cancellationToken);

            return Task.CompletedTask;
        }

        private static void MergeSortImpl(int[] a, int[] buffer, int left, int right, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            if (left >= right)
                return;

            int mid = left + ((right - left) >> 1);

            MergeSortImpl(a, buffer, left, mid, token);
            MergeSortImpl(a, buffer, mid + 1, right, token);

            Merge(a, buffer, left, mid, right, token);
        }

        private static void Merge(int[] a, int[] buffer, int left, int mid, int right, CancellationToken token)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if ((k & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                if (a[i] <= a[j])
                    buffer[k++] = a[i++];
                else
                    buffer[k++] = a[j++];
            }

            while (i <= mid)
                buffer[k++] = a[i++];

            while (j <= right)
                buffer[k++] = a[j++];

            for (int x = left; x <= right; x++)
            {
                if ((x & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                a[x] = buffer[x];
            }
        }
    }