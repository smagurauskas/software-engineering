using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class MemoryAllocations1
{
    private const int Count = 1_500_000;

    // #region benchmark
    [Benchmark(Baseline = true)]
    public List<int> AllocateIncrementally()
    {
        var list = new List<int>();

        for (int i = 0; i < Count; i++)
            list.Add(i);

        return list;
    }

    [Benchmark]
    public List<int> AllocateWithCapacity()
    {
        var list = new List<int>(Count);

        for (int i = 0; i < Count; i++)
            list.Add(i);

        return list;
    }
    // #endregion benchmark
}
