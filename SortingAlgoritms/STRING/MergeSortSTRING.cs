namespace SortingAlgorithms.STRING;

public sealed class MergeSortSTRING : ISort
    {
        public string GetName() => "MergeSort (string)";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not string[] a)
                throw new NotSupportedException($"{GetName()} supports only string[]");

            if (a.Length <= 1)
                return Task.CompletedTask;

            IComparer<string> stringComparer =
                comparer is IComparer<string> sc
                    ? sc
                    : StringComparer.CurrentCulture; 

            var buffer = new string[a.Length];
            MergeSortImpl(a, buffer, 0, a.Length - 1, stringComparer, cancellationToken);

            return Task.CompletedTask;
        }

        private static void MergeSortImpl(
            string[] a,
            string[] buffer,
            int left,
            int right,
            IComparer<string> comparer,
            CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            if (left >= right)
                return;

            int mid = left + ((right - left) >> 1);

            MergeSortImpl(a, buffer, left, mid, comparer, token);
            MergeSortImpl(a, buffer, mid + 1, right, comparer, token);

            Merge(a, buffer, left, mid, right, comparer, token);
        }

        private static void Merge(
            string[] a,
            string[] buffer,
            int left,
            int mid,
            int right,
            IComparer<string> comparer,
            CancellationToken token)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if ((k & 0x3FFF) == 0)
                    token.ThrowIfCancellationRequested();

                if (comparer.Compare(a[i], a[j]) <= 0)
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