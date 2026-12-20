using BenchmarkDotNet.Attributes;

public class MemoryLocality5
{
    // 2^23 = 8,388,608 numbers: 16 MB of shorts, 32 MB of ints, 64 MB of longs
    private const int Count = 1 << 23;

    private readonly short[] shorts = new short[Count];
    private readonly int[] ints = new int[Count];
    private readonly long[] longs = new long[Count];

    // #region order
    // The indexes to read, in order: 0, 1, 2, ...
    private readonly int[] inOrder = Enumerable.Range(0, Count).ToArray();

    // The same indexes, shuffled: 5130771, 211854, 7712018, ...
    private readonly int[] shuffled = Enumerable.Range(0, Count).ToArray();
    // #endregion order

    [GlobalSetup]
    public void Setup()
    {
        new Random(42).Shuffle(shuffled);
        for (int i = 0; i < Count; i++)
        {
            shorts[i] = (short)(i % 100);
            ints[i] = i % 100;
            longs[i] = i % 100;
        }
    }

    // #region benchmark
    [Benchmark(Baseline = true)]
    public long IntsInOrder() => Sum(ints, inOrder);

    [Benchmark]
    public long ShortsShuffled() => Sum(shorts, shuffled); // 16 MB

    [Benchmark]
    public long IntsShuffled() => Sum(ints, shuffled); // 32 MB

    [Benchmark]
    public long LongsShuffled() => Sum(longs, shuffled); // 64 MB

    private static long Sum<T>(T[] numbers, int[] order)
        where T : struct, System.Numerics.INumber<T>
    {
        long sum = 0;
        foreach (var index in order)
            sum += long.CreateTruncating(numbers[index]);
        return sum;
    }
    // #endregion benchmark
}
