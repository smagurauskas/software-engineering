using BenchmarkDotNet.Attributes;

public class BranchPrediction1
{
    private static readonly int[] RandomNumbers = Enumerable
        .Range(0, 1_000_000)
        .OrderBy(_ => Random.Shared.Next())
        .ToArray();

    private static readonly int[] SortedNumbers = RandomNumbers.Order().ToArray();

    // #region benchmark
    [Benchmark(Baseline = true)]
    public int RandomOrder() => Sum(RandomNumbers);

    [Benchmark]
    public int SortedOrder() => Sum(SortedNumbers);

    private static int Sum(int[] numbers)
    {
        int sum = 0;
        foreach (var number in numbers)
        {
            if (number < 500_000)
                sum += number;
            else
                sum -= number;
        }
        return sum;
    }
    // #endregion benchmark
}
