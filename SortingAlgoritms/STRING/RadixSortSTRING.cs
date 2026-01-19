using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SortingAlgorithms.STRING;

public sealed class RadixSortSTRING : ISort
{
    public string GetName() => "RadixSortSTRING (string)";

    public Task SortAsync<T>(T[] array, IComparer<T>? comparer = null, CancellationToken cancellationToken = default)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));

        if (array is not string[] a)
            throw new NotSupportedException($"{GetName()} supports only string[] (ASCII, ascending). Comparer is ignored.");

        if (a.Length <= 1) return Task.CompletedTask;

        RadixSortAscii(a, cancellationToken);
        return Task.CompletedTask;
    }

    private static void RadixSortAscii(string[] a, CancellationToken token)
    {
        int n = a.Length;

        int maxLen = 0;
        for (int i = 0; i < n; i++)
        {
            if ((i & 0x3FFFF) == 0) token.ThrowIfCancellationRequested();
            if (a[i] != null && a[i].Length > maxLen)
                maxLen = a[i].Length;
        }

        var buffer = new string[n];

        var count = new int[257];

        string[] src = a;
        string[] dst = buffer;

        for (int pos = maxLen - 1; pos >= 0; pos--)
        {
            token.ThrowIfCancellationRequested();
            Array.Clear(count, 0, count.Length);

            for (int i = 0; i < n; i++)
            {
                if ((i & 0x3FFFF) == 0) token.ThrowIfCancellationRequested();

                string s = src[i];
                int bucket = 0;

                if (s != null && pos < s.Length)
                    bucket = (byte)s[pos] + 1; 

                count[bucket]++;
            }

            int sum = 0;
            for (int b = 0; b < count.Length; b++)
            {
                int c = count[b];
                count[b] = sum;
                sum += c;
            }

            for (int i = 0; i < n; i++)
            {
                if ((i & 0x3FFFF) == 0) token.ThrowIfCancellationRequested();

                string s = src[i];
                int bucket = 0;

                if (s != null && pos < s.Length)
                    bucket = (byte)s[pos] + 1;

                dst[count[bucket]++] = s;
            }

            (src, dst) = (dst, src);
        }

        if (!ReferenceEquals(src, a))
            Array.Copy(src, a, n);
    }
}
