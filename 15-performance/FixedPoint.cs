using BenchmarkDotNet.Attributes;

// A million lines of shop orders: a price and a quantity each
public class FixedPoint
{
    private const int Count = 1_000_000;

    // The same prices three ways: 12.34 is 12.34m, 12.34 and 1234 cents
    private readonly decimal[] decimalPrices = new decimal[Count];
    private readonly double[] doublePrices = new double[Count];
    private readonly long[] centPrices = new long[Count];
    private readonly int[] quantities = new int[Count];

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        for (int i = 0; i < Count; i++)
        {
            long cents = random.Next(1_00, 1000_00); // 1.00 - 1000.00
            centPrices[i] = cents;
            decimalPrices[i] = cents / 100m;
            doublePrices[i] = cents / 100.0;
            quantities[i] = random.Next(1, 100);
        }

        if (Decimal() != Cents() / 100m)
            throw new InvalidOperationException("Decimal and cents disagree");
    }

    // #region benchmark
    // #region decimal
    // Total value of the orders: price * quantity
    [Benchmark(Baseline = true)]
    public decimal Decimal()
    {
        decimal total = 0;
        for (int i = 0; i < Count; i++)
            total += decimalPrices[i] * quantities[i];
        return total;
    }
    // #endregion decimal

    // #region double
    // Fast, but not exact: 0.1 + 0.2 != 0.3
    [Benchmark]
    public double Double()
    {
        double total = 0;
        for (int i = 0; i < Count; i++)
            total += doublePrices[i] * quantities[i];
        return total;
    }
    // #endregion double

    // #region cents
    // Exact, in cents
    [Benchmark]
    public long Cents()
    {
        long total = 0;
        for (int i = 0; i < Count; i++)
            total += centPrices[i] * quantities[i];
        return total;
    }
    // #endregion cents
    // #endregion benchmark
}
