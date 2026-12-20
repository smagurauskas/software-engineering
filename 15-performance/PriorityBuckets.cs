using BenchmarkDotNet.Attributes;

// A job queue with 20,000 priority levels: how many jobs wait at each priority.
// Updates arrive as "priority P now has N jobs" (0: none), and after each one
// the scheduler needs the highest priority that has jobs.
public class PriorityBuckets
{
    private const int Updates = 100_000;
    private const int Priorities = 20_000;

    private readonly (int Priority, int Jobs)[] updates = new (int, int)[Updates];

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        for (int i = 0; i < Updates; i++)
        {
            // Most updates are near the highest priorities
            int priority = Priorities - 1 - (int)(random.NextDouble() * random.NextDouble() * 2_000);
            int jobs = random.Next(3) == 0 ? 0 : random.Next(1, 10_000);
            updates[i] = (priority, jobs);
        }

        if (SortedDictionaryQueue() != ArrayQueue())
            throw new InvalidOperationException("The queues disagree");
    }

    // #region sorted
    [Benchmark(Baseline = true)]
    public long SortedDictionaryQueue()
    {
        // Highest priority first
        var waiting = new SortedDictionary<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        long checksum = 0;

        foreach (var (priority, jobs) in updates)
        {
            if (jobs == 0)
                waiting.Remove(priority);
            else
                waiting[priority] = jobs;

            checksum += waiting.Count > 0 ? waiting.First().Key : -1; // the highest priority
        }
        return checksum;
    }
    // #endregion sorted

    // #region array
    [Benchmark]
    public long ArrayQueue()
    {
        // One slot per priority; allocated once, at startup in a real system
        var waiting = new int[Priorities];
        int highest = -1;
        long checksum = 0;

        foreach (var (priority, jobs) in updates)
        {
            waiting[priority] = jobs;

            if (jobs > 0 && priority > highest)
                highest = priority;
            else if (jobs == 0 && priority == highest)
                while (highest >= 0 && waiting[highest] == 0) // usually only a few steps
                    highest--;

            checksum += highest;
        }
        return checksum;
    }
    // #endregion array
}
