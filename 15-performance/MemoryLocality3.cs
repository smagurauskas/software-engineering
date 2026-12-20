using BenchmarkDotNet.Attributes;

public class MemoryLocality3
{
    private readonly int[] numbers = Enumerable.Range(0, 100_000).ToArray();

    // #region benchmark
    // #region array
    [Benchmark(Baseline = true)]
    public int SumArray()
    {
        int[] buffer = numbers;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i];
        return sum;
    }
    // #endregion array

    // #region span
    [Benchmark]
    public int SumSpan()
    {
        Span<int> buffer = numbers;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i];
        return sum;
    }
    // #endregion span

    // #region memory
    [Benchmark]
    public int SumMemory()
    {
        Memory<int> buffer = numbers;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer.Span[i];
        return sum;
    }
    // #endregion memory
    // #endregion benchmark
}
