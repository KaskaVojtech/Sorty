namespace SortingAlgorithms.INT;

public sealed class RadixSortINT : ISort
    {
        public string GetName() => "RadixSort";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not int[] a)
                throw new NotSupportedException($"{GetName()} supports only int[] (ascending). Comparer is ignored.");

            if (a.Length <= 1) return Task.CompletedTask;

            RadixSortInt32(a, cancellationToken);
            return Task.CompletedTask;
        }

        private static void RadixSortInt32(int[] a, CancellationToken token)
        {
            int n = a.Length;

            var buffer = new int[n];

            var count = new int[256];

            int[] src = a;
            int[] dst = buffer;

            for (int shift = 0; shift < 32; shift += 8)
            {
                token.ThrowIfCancellationRequested();

                Array.Clear(count, 0, 256);

                for (int i = 0; i < n; i++)
                {
                    if ((i & 0x3FFFF) == 0) token.ThrowIfCancellationRequested(); // občas

                    uint x = (uint)(src[i] ^ int.MinValue);
                    int bucket = (int)((x >> shift) & 0xFF);
                    count[bucket]++;
                }

                int sum = 0;
                for (int b = 0; b < 256; b++)
                {
                    int c = count[b];
                    count[b] = sum;
                    sum += c;
                }

                for (int i = 0; i < n; i++)
                {
                    if ((i & 0x3FFFF) == 0) token.ThrowIfCancellationRequested();

                    int v = src[i];
                    uint x = (uint)(v ^ int.MinValue);
                    int bucket = (int)((x >> shift) & 0xFF);

                    dst[count[bucket]++] = v;
                }

                (src, dst) = (dst, src);
            }

            if (!ReferenceEquals(src, a))
                Array.Copy(src, a, n);
        }
    }