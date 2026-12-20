using BenchmarkDotNet.Attributes;

public class BranchPrediction4
{
    private static readonly int[] RandomNumbers = Enumerable
        .Range(0, 1_000_000)
        .OrderBy(_ => Random.Shared.Next())
        .ToArray();

    private static readonly int[] SortedNumbers = RandomNumbers.Order().ToArray();

    // #region branch
    private static int CountEven(int[] numbers)
    {
        int count = 0;
        foreach (var number in numbers)
        {
            if (number % 2 == 0)
                count++;
        }
        return count;
    }
    // #endregion branch

    // #region no-branch
    private static int CountEvenNoBranch(int[] numbers)
    {
        int count = 0;
        foreach (var number in numbers)
        {
            // The lowest bit is 0 for even numbers: 1 - bit adds 1 for even, 0 for odd
            count += 1 - (number & 1);
        }
        return count;
    }
    // #endregion no-branch

    [Benchmark(Baseline = true)]
    public int BranchRandom() => CountEven(RandomNumbers);

    [Benchmark]
    public int BranchSorted() => CountEven(SortedNumbers);

    [Benchmark]
    public int NoBranchRandom() => CountEvenNoBranch(RandomNumbers);

    [Benchmark]
    public int NoBranchSorted() => CountEvenNoBranch(SortedNumbers);
}
