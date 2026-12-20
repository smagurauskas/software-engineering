using System.Runtime.Intrinsics;
using BenchmarkDotNet.Attributes;

public class Simd1
{
    // 0..999, so that the sums of the vector lanes cannot overflow an int
    private readonly int[] numbers = Enumerable.Range(0, 800_000).Select(_ => Random.Shared.Next(0, 1000)).ToArray();

    [GlobalSetup]
    public void Check()
    {
        long expected = Scalar();
        if (Vector128Sum() != expected || Vector256Sum() != expected || Vector512Sum() != expected || LinqSum() != expected)
            throw new InvalidOperationException("The sums differ");
    }

    // #region scalar
    [Benchmark(Baseline = true)]
    public long Scalar()
    {
        long sum = 0;
        foreach (var number in numbers)
            sum += number;
        return sum;
    }
    // #endregion scalar

    // #region vector256
    [Benchmark]
    public long Vector256Sum()
    {
        ReadOnlySpan<int> span = numbers;
        var sums = Vector256<int>.Zero; // 8 running sums, one per lane

        int i = 0;
        for (; i <= span.Length - Vector256<int>.Count; i += Vector256<int>.Count)
            sums += Vector256.Create(span.Slice(i, Vector256<int>.Count)); // adds 8 ints at once

        long sum = Vector256.Sum(sums);
        for (; i < span.Length; i++) // the leftover elements, fewer than 8
            sum += span[i];
        return sum;
    }
    // #endregion vector256

    [Benchmark]
    public long Vector128Sum()
    {
        ReadOnlySpan<int> span = numbers;
        var sums = Vector128<int>.Zero;

        int i = 0;
        for (; i <= span.Length - Vector128<int>.Count; i += Vector128<int>.Count)
            sums += Vector128.Create(span.Slice(i, Vector128<int>.Count));

        long sum = Vector128.Sum(sums);
        for (; i < span.Length; i++)
            sum += span[i];
        return sum;
    }

    [Benchmark]
    public long Vector512Sum()
    {
        ReadOnlySpan<int> span = numbers;
        var sums = Vector512<int>.Zero;

        int i = 0;
        for (; i <= span.Length - Vector512<int>.Count; i += Vector512<int>.Count)
            sums += Vector512.Create(span.Slice(i, Vector512<int>.Count));

        long sum = Vector512.Sum(sums);
        for (; i < span.Length; i++)
            sum += span[i];
        return sum;
    }

    // #region linq
    [Benchmark]
    public long LinqSum() => numbers.Sum(); // vectorized inside .NET
    // #endregion linq
}
