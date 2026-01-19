using System.Diagnostics;

namespace SortingAlgorithms;

public class SortHandler
{
    private TimeSpan _timeout;

    public SortHandler(TimeSpan? timeout = null)
    {
        _timeout = timeout ?? TimeSpan.FromHours(1);
    }
 
    public async Task TestSort<T>(ISort sorter, T[] data, IComparer<T>? comparer = null, CancellationToken externalCancellationToken = default)
    {
        if (sorter is null) throw new ArgumentNullException(nameof(sorter));
        if (data is null) throw new ArgumentNullException(nameof(data));
        
        comparer ??= Comparer<T>.Default;
        
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(externalCancellationToken);
        cts.CancelAfter(_timeout);
        
        var sw = Stopwatch.StartNew();
        
        bool timedOut = false;
        
        try
        {
            await sorter.SortAsync(data, comparer, cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested && !externalCancellationToken.IsCancellationRequested)
        {
            timedOut = true;
        }
        catch (OperationCanceledException) when (externalCancellationToken.IsCancellationRequested)
        {
        }
        finally
        {
            sw.Stop();
        }
        
        double percentSorted = SortingAnalysis.PercentSorted(data, comparer);

        Console.WriteLine($"Algoritmus: {sorter.GetName()}");
        Console.WriteLine($"Cas: {sw.Elapsed}");
        Console.WriteLine($"Timeout utnul sort: {(timedOut ? "ANO" : "NE")}");
        Console.WriteLine($"Setrideni: {percentSorted:F4} %");
    }
        
}