using BenchmarkDotNet.Attributes;

// One round trip: the benchmark thread hands a message to a worker thread,
// and waits for the worker's answer
public class SpinOrBlock
{
    private const int RoundTrips = 10_000;

    private volatile bool stop;

    // #region block
    private readonly AutoResetEvent ping = new(false);
    private readonly AutoResetEvent pong = new(false);

    private void BlockingWorker()
    {
        while (true)
        {
            ping.WaitOne(); // the OS puts the thread to sleep until Set
            if (stop)
                return;
            pong.Set();
        }
    }
    // #endregion block

    // #region spin
    private long sent;
    private long answered;

    private void SpinningWorker()
    {
        long seen = 0;
        while (!stop)
        {
            if (Volatile.Read(ref sent) != seen) // checks again and again, never sleeps
            {
                seen = Volatile.Read(ref sent);
                Volatile.Write(ref answered, seen);
            }
        }
    }
    // #endregion spin

    private Thread blocking = null!;
    private Thread spinning = null!;

    [GlobalSetup]
    public void Start()
    {
        blocking = new Thread(BlockingWorker) { IsBackground = true };
        spinning = new Thread(SpinningWorker) { IsBackground = true };
        blocking.Start();
        spinning.Start();
    }

    [GlobalCleanup]
    public void Stop()
    {
        stop = true;
        ping.Set();
        blocking.Join();
        spinning.Join();
    }

    // #region benchmark
    [Benchmark(Baseline = true, OperationsPerInvoke = RoundTrips)]
    public void Block()
    {
        for (int i = 0; i < RoundTrips; i++)
        {
            ping.Set();
            pong.WaitOne();
        }
    }

    [Benchmark(OperationsPerInvoke = RoundTrips)]
    public void Spin()
    {
        for (int i = 0; i < RoundTrips; i++)
        {
            long message = Volatile.Read(ref sent) + 1;
            Volatile.Write(ref sent, message);
            while (Volatile.Read(ref answered) != message) { }
        }
    }
    // #endregion benchmark
}
