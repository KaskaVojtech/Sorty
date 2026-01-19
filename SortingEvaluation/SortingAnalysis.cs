namespace SortingAlgorithms;

public class SortingAnalysis
{
    public static double PercentSorted<T>(T[] data, IComparer<T> comparer)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (comparer == null) throw new ArgumentNullException(nameof(comparer));
        
        int n = data.Length;
        if (n <= 1) return 100.0;

        long ok = 0;
        for (int i = 1; i < n; i++)
        { 

            if (comparer.Compare(data[i - 1], data[i]) <= 0)
                ok++;
        }
        
        return (double)ok * 100.0 / (n - 1);
    }
}