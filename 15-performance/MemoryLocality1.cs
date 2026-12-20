using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class MemoryLocality1
{
    private const int Count = 100_000;

    // #region benchmark
    // #region heap
    [Benchmark(Baseline = true)]
    public int HeapArray()
    {
        int[] buffer = new int[Count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = i;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i];
        return sum;
    }
    // #endregion heap

    // #region stack
    [Benchmark]
    public int StackArray()
    {
        Span<int> buffer = stackalloc int[Count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = i;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i];
        return sum;
    }
    // #endregion stack

    // #region boxed
    [Benchmark]
    public int HeapArrayBoxedSum()
    {
        int[] buffer = new int[Count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = i;

        object sum = 0; // every += allocates a new box on the heap
        for (int i = 0; i < buffer.Length; i++)
            sum = (int)sum + buffer[i];
        return (int)sum;
    }
    // #endregion boxed
    // #endregion benchmark
}
