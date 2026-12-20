using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;

// The spinning round trip of SpinOrBlock, with both threads pinned to chosen
// logical processors. Windows only.
//
// On the Ryzen 9 5900X: 12 cores in two chiplets (CCDs) of 6, each core runs 2
// hardware threads. Windows numbers them 0, 1 = core 0; 2, 3 = core 1; ...
// 0 - 11 are the first chiplet, 12 - 23 the second.
public partial class ThreadPinning
{
    private const int RoundTrips = 10_000;
    private const int MainProcessor = 2;

    // #region pin
    [DllImport("kernel32")]
    private static extern nint GetCurrentThread();

    [DllImport("kernel32")]
    private static extern nuint SetThreadAffinityMask(nint thread, nuint mask);

    // From now on, the current thread runs only on this logical processor
    private static void PinTo(int processor) => SetThreadAffinityMask(GetCurrentThread(), (nuint)1 << processor);
    // #endregion pin

    [Params("NotPinned", "SameCore", "SameChiplet", "OtherChiplet")]
    public string Placement { get; set; } = "";

    private int? WorkerProcessor =>
        Placement switch
        {
            "SameCore" => MainProcessor + 1, // the other hardware thread of the same core
            "SameChiplet" => MainProcessor + 2, // the next core
            "OtherChiplet" => MainProcessor + 12,
            _ => null,
        };

    private long sent;
    private long answered;
    private volatile bool stop;
    private Thread worker = null!;

    [GlobalSetup]
    public void Start()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Pinning is implemented for Windows only");

        stop = false;
        if (WorkerProcessor is not null)
            PinTo(MainProcessor);
        else
            SetThreadAffinityMask(GetCurrentThread(), (nuint)((1L << Environment.ProcessorCount) - 1));

        worker = new Thread(() =>
        {
            if (WorkerProcessor is int processor)
                PinTo(processor);

            long seen = 0;
            while (!stop)
            {
                if (Volatile.Read(ref sent) != seen)
                {
                    seen = Volatile.Read(ref sent);
                    Volatile.Write(ref answered, seen);
                }
            }
        });
        worker.Start();
    }

    [GlobalCleanup]
    public void Stop()
    {
        stop = true;
        worker.Join();
    }

    [Benchmark(OperationsPerInvoke = RoundTrips)]
    public void RoundTrip()
    {
        for (int i = 0; i < RoundTrips; i++)
        {
            long message = Volatile.Read(ref sent) + 1;
            Volatile.Write(ref sent, message);
            while (Volatile.Read(ref answered) != message) { }
        }
    }
}
