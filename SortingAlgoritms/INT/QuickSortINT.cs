namespace SortingAlgorithms.INT;

 public sealed class QuickSortINT : ISort
    {
        public string GetName() => "QuickSort";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not int[] a)
                throw new NotSupportedException($"{GetName()} supports only int[]");

            if (a.Length <= 1) return Task.CompletedTask;

            QuickSortImpl(a, cancellationToken);
            return Task.CompletedTask;
        }

        private static void QuickSortImpl(int[] a, CancellationToken token)
        {
            const int INSERTION_THRESHOLD = 32;

            var stack = new (int lo, int hi)[64];
            int sp = 0;
            stack[sp++] = (0, a.Length - 1);

            while (sp > 0)
            {
                token.ThrowIfCancellationRequested();

                var (lo, hi) = stack[--sp];
                if (hi - lo <= INSERTION_THRESHOLD)
                {
                    InsertionSortRange(a, lo, hi, token);
                    continue;
                }

                int p = PartitionMedianOfThree(a, lo, hi, token);

                int leftLo = lo, leftHi = p;
                int rightLo = p + 1, rightHi = hi;

                int leftSize = leftHi - leftLo;
                int rightSize = rightHi - rightLo;

                if (leftSize > rightSize)
                {
                    if (leftLo < leftHi) stack[sp++] = (leftLo, leftHi);
                    if (rightLo < rightHi) stack[sp++] = (rightLo, rightHi);
                }
                else
                {
                    if (rightLo < rightHi) stack[sp++] = (rightLo, rightHi);
                    if (leftLo < leftHi) stack[sp++] = (leftLo, leftHi);
                }

                if (sp >= stack.Length - 2)
                    Array.Resize(ref stack, stack.Length * 2);
            }
        }

        private static int PartitionMedianOfThree(int[] a, int lo, int hi, CancellationToken token)
        {
            int mid = lo + ((hi - lo) >> 1);

            if (a[mid] < a[lo]) (a[mid], a[lo]) = (a[lo], a[mid]);
            if (a[hi] < a[lo]) (a[hi], a[lo]) = (a[lo], a[hi]);
            if (a[hi] < a[mid]) (a[hi], a[mid]) = (a[mid], a[hi]);

            int pivot = a[mid];

            int i = lo - 1;
            int j = hi + 1;

            while (true)
            {
                do
                {
                    i++;
                    if ((i & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
                } while (a[i] < pivot);

                do
                {
                    j--;
                    if ((j & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
                } while (a[j] > pivot);

                if (i >= j)
                    return j; 

                (a[i], a[j]) = (a[j], a[i]);
            }
        }

        private static void InsertionSortRange(int[] a, int lo, int hi, CancellationToken token)
        {
            for (int i = lo + 1; i <= hi; i++)
            {
                if ((i & 0x3FFF) == 0) token.ThrowIfCancellationRequested();

                int key = a[i];
                int j = i - 1;

                while (j >= lo && a[j] > key)
                {
                    a[j + 1] = a[j];
                    j--;
                }

                a[j + 1] = key;
            }
        }
    }