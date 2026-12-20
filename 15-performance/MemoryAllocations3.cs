using System.Buffers;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class MemoryAllocations3
{
    private const int ArraySize = 10_000;
    private const int Iterations = 10_000;

    private static long Sum(int[] array, int length)
    {
        long sum = 0;
        for (int i = 0; i < length; i++)
            sum += array[i];
        return sum;
    }

    // #region benchmark
    // #region new
    [Benchmark(Baseline = true)]
    public long NewArrayEachTime()
    {
        long acc = 0;
        for (int i = 0; i < Iterations; i++)
        {
            var array = new int[ArraySize];
            for (int j = 0; j < ArraySize; j++)
                array[j] = j;

            acc += Sum(array, ArraySize);
        }
        return acc;
    }
    // #endregion new

    // #region rent
    [Benchmark]
    public long RentFromArrayPool()
    {
        long acc = 0;
        for (int i = 0; i < Iterations; i++)
        {
            // May be larger than asked for
            var array = ArrayPool<int>.Shared
                .Rent(ArraySize);
            for (int j = 0; j < ArraySize; j++)
                array[j] = j;

            acc += Sum(array, ArraySize);
            ArrayPool<int>.Shared.Return(array);
        }
        return acc;
    }
    // #endregion rent
    // #endregion benchmark
}
