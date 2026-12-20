using BenchmarkDotNet.Attributes;

public class FalseSharing
{
    private const int Threads = 4;
    private const int Increments = 5_000_000;

    // #region benchmark
    // Each thread counts in its own slot of the array
    [Benchmark(Baseline = true)]
    public long[] Adjacent() => Count(slotDistance: 1); // slots 8 bytes apart: one cache line

    [Benchmark]
    public long[] Padded() => Count(slotDistance: 16); // slots 128 bytes apart: own cache lines

    private static long[] Count(int slotDistance)
    {
        var counters = new long[Threads * slotDistance];
        var threads = Enumerable
            .Range(0, Threads)
            .Select(t => new Thread(() =>
            {
                ref long counter = ref counters[t * slotDistance];
                for (int i = 0; i < Increments; i++)
                    Interlocked.Increment(ref counter);
            }))
            .ToList();

        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
        return counters;
    }
    // #endregion benchmark
}
