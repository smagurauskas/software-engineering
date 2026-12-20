using BenchmarkDotNet.Attributes;

public class PageFaults
{
    private const int Size = 64 * 1024 * 1024; // 64 MB: 16,384 pages of 4 KB

    private readonly byte[] used = new byte[Size];

    [GlobalSetup]
    public void Setup() => WriteEveryPage(used);

    // #region benchmark
    [Benchmark(Baseline = true)]
    public int FirstPass()
    {
        var array = new byte[Size]; // a new array: no memory behind its pages yet
        return WriteEveryPage(array);
    }

    [Benchmark]
    public int SecondPass() => WriteEveryPage(used); // the same size, written once before

    private static int WriteEveryPage(byte[] array)
    {
        int pages = 0;
        for (int i = 0; i < array.Length; i += 4096, pages++)
            array[i] = 1; // one byte in every 4 KB page
        return pages;
    }
    // #endregion benchmark
}
