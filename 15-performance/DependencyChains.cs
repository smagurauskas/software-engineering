using BenchmarkDotNet.Attributes;

public class DependencyChains
{
    // 800 KB: fits in the caches, so memory is not the limit
    private readonly double[] numbers = Enumerable.Range(0, 100_000).Select(i => i * 0.5).ToArray();

    // #region benchmark
    // #region one
    [Benchmark(Baseline = true)]
    public double OneSum()
    {
        double sum = 0;
        for (int i = 0; i < numbers.Length; i++)
            sum += numbers[i]; // waits for the last +=
        return sum;
    }
    // #endregion one

    // #region four
    [Benchmark]
    public double FourSums()
    {
        double a = 0, b = 0, c = 0, d = 0;
        int i = 0;
        for (; i <= numbers.Length - 4; i += 4)
        {
            // Four independent chains
            a += numbers[i];
            b += numbers[i + 1];
            c += numbers[i + 2];
            d += numbers[i + 3];
        }
        for (; i < numbers.Length; i++)
            a += numbers[i];
        return a + b + c + d;
    }
    // #endregion four
    // #endregion benchmark
}
