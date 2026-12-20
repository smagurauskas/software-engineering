using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class MemoryLocality2
{
    private const int Count = 100_000;

    // #region benchmark
    // #region struct
    public struct NumberStruct
    {
        public int Number;
    }

    [Benchmark(Baseline = true)]
    public int StructArray()
    {
        var buffer = new NumberStruct[Count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i].Number = i;

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i].Number;
        return sum;
    }
    // #endregion struct

    // #region class
    public class NumberClass
    {
        public int Number;
    }

    [Benchmark]
    public int ClassArray()
    {
        var buffer = new NumberClass[Count];
        for (int i = 0; i < buffer.Length; i++)
            buffer[i] = new NumberClass { Number = i };

        int sum = 0;
        for (int i = 0; i < buffer.Length; i++)
            sum += buffer[i].Number;
        return sum;
    }
    // #endregion class
    // #endregion benchmark
}
