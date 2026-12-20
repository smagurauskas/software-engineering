using BenchmarkDotNet.Attributes;

public class MemoryLocality3_2
{
    private readonly int[] numbers = new int[1_000_000];

    // #region benchmark
    // #region array
    [Benchmark(Baseline = true)]
    public int[] FillArray()
    {
        int[] buffer = numbers;
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = i;
        return buffer;
    }
    // #endregion array

    // #region span
    [Benchmark]
    public int[] FillSpan()
    {
        Span<int> span = numbers;
        for (int i = 0; i < span.Length; i++)
            span[i] = i;
        return numbers;
    }
    // #endregion span

    // #region memory
    [Benchmark]
    public int[] FillMemorySpanOnce()
    {
        Memory<int> buffer = numbers;
        Span<int> span = buffer.Span; // taken once, outside the loop
        for (int i = 0; i < span.Length; i++)
            span[i] = i;
        return numbers;
    }
    // #endregion memory
    // #endregion benchmark
}
