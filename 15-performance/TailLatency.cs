using System.Diagnostics;

// Times every message separately, and reports the slowest ones: BenchmarkDotNet
// reports averages, and an average hides the garbage collector's pauses.
// Runs with the JIT: dotnet run -c Release -- latency
public static class TailLatency
{
    private const int Messages = 5_000_000;
    private const int Window = 500_000;

    // #region handlers
    // Allocates a new reading and a new string for every message, and keeps the
    // last 500,000 readings: like a list of recent ones, which the GC has to scan
    public sealed record Reading(string Sensor, decimal Temperature, int Count);

    private static readonly Reading[] recent = new Reading[Window];

    private static void Allocating(int i) =>
        recent[i % Window] = new Reading("SENSOR" + (i % 100), 21.75m + i % 100, 100);

    // Writes the same data into structs allocated once, at startup
    public struct ReadingSlot
    {
        public int SensorId;
        public long Hundredths;
        public int Count;
    }

    private static readonly ReadingSlot[] slots = new ReadingSlot[Window];

    private static void NoAllocation(int i)
    {
        ref var slot = ref slots[i % Window];
        slot.SensorId = i % 100;
        slot.Hundredths = 2175 + i % 100 * 100;
        slot.Count = 100;
    }
    // #endregion handlers

    public static void Run(string projectDirectory)
    {
        Measure(Allocating, Messages / 5); // warm-up: compile the code, fill the window
        Measure(NoAllocation, Messages / 5);

        var rows = new[] { Row("Allocating", Measure(Allocating, Messages)), Row("NoAllocation", Measure(NoAllocation, Messages)) };
        var table = string.Join(
            '\n',
            [
                "| Handler | Median | 99% | 99.9% | 99.99% | Slowest | GC pauses |",
                "|---|---:|---:|---:|---:|---:|---:|",
                .. rows,
            ]
        );

        File.WriteAllText(Path.Combine(projectDirectory, "results", "TailLatency.md"), table + "\n");
        Console.WriteLine(table);
    }

    private static (long[] Ticks, int Collections, TimeSpan Paused) Measure(Action<int> handle, int count)
    {
        var ticks = new long[count];
        GC.Collect();
        int collections = GC.CollectionCount(0);
        var paused = GC.GetTotalPauseDuration();

        for (int i = 0; i < count; i++)
        {
            long start = Stopwatch.GetTimestamp();
            handle(i);
            ticks[i] = Stopwatch.GetTimestamp() - start;
        }

        return (ticks, GC.CollectionCount(0) - collections, GC.GetTotalPauseDuration() - paused);
    }

    private static string Row(string name, (long[] Ticks, int Collections, TimeSpan Paused) result)
    {
        var sorted = result.Ticks.Order().ToArray();
        string At(double percentile) => Format(sorted[(int)(percentile * (sorted.Length - 1))]);
        return $"| {name} | {At(0.5)} | {At(0.99)} | {At(0.999)} | {At(0.9999)} | {Format(sorted[^1])} "
            + $"| {result.Collections}, {result.Paused.TotalMilliseconds:F0} ms in total |";
    }

    // The timer counts in 100 ns steps on Windows: anything faster shows as < 0.1 µs
    private static string Format(long ticks)
    {
        double microseconds = ticks * 1_000_000.0 / Stopwatch.Frequency;
        return microseconds < 0.1 ? "< 0.1 µs"
            : microseconds < 1000 ? $"{microseconds:F1} µs"
            : $"{microseconds / 1000:F1} ms";
    }
}
