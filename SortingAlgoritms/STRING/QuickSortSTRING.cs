using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SortingAlgorithms.STRING
{
    public sealed class QuickSortSTRING : ISort
    {
        public string GetName() => "QuickSort (string)";

        public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
        {
            if (array is null) throw new ArgumentNullException(nameof(array));

            if (array is not string[] a)
                throw new NotSupportedException($"{GetName()} supports only string[]");

            if (a.Length <= 1) return Task.CompletedTask;

            IComparer<string> stringComparer =
                comparer is IComparer<string> sc
                    ? sc
                    : StringComparer.CurrentCulture;

            QuickSortImpl(a, stringComparer, cancellationToken);
            return Task.CompletedTask;
        }

        private static void QuickSortImpl(string[] a, IComparer<string> comparer, CancellationToken token)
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
                    InsertionSortRange(a, lo, hi, comparer, token);
                    continue;
                }

                int p = PartitionMedianOfThree(a, lo, hi, comparer, token);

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

        private static int PartitionMedianOfThree(
            string[] a, int lo, int hi, IComparer<string> comparer, CancellationToken token)
        {
            int mid = lo + ((hi - lo) >> 1);

            if (comparer.Compare(a[mid], a[lo]) < 0) (a[mid], a[lo]) = (a[lo], a[mid]);
            if (comparer.Compare(a[hi], a[lo]) < 0) (a[hi], a[lo]) = (a[lo], a[hi]);
            if (comparer.Compare(a[hi], a[mid]) < 0) (a[hi], a[mid]) = (a[mid], a[hi]);

            string pivot = a[mid];

            int i = lo - 1;
            int j = hi + 1;

            while (true)
            {
                do
                {
                    i++;
                    if ((i & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
                } while (comparer.Compare(a[i], pivot) < 0);

                do
                {
                    j--;
                    if ((j & 0x3FFF) == 0) token.ThrowIfCancellationRequested();
                } while (comparer.Compare(a[j], pivot) > 0);

                if (i >= j)
                    return j;

                (a[i], a[j]) = (a[j], a[i]);
            }
        }

        private static void InsertionSortRange(
            string[] a, int lo, int hi, IComparer<string> comparer, CancellationToken token)
        {
            for (int i = lo + 1; i <= hi; i++)
            {
                if ((i & 0x3FFF) == 0) token.ThrowIfCancellationRequested();

                string key = a[i];
                int j = i - 1;

                while (j >= lo && comparer.Compare(a[j], key) > 0)
                {
                    a[j + 1] = a[j];
                    j--;
                }

                a[j + 1] = key;
            }
        }
    }
}
