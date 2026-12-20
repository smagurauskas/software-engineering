using System.Numerics;
using System.Runtime.Intrinsics;
using BenchmarkDotNet.Attributes;

public class Simd2
{
    // ASCII text, one byte per character
    private readonly byte[] text = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "LoremIpsum.txt"));

    private static ReadOnlySpan<byte> Needle => "cat"u8;

    [GlobalSetup]
    public void Check()
    {
        int expected = text.AsSpan().IndexOf(Needle);
        if (expected < 0 || Loop() != expected || Vector() != expected)
            throw new InvalidOperationException($"Expected {expected}, got {Loop()} and {Vector()}");
    }

    // #region loop
    [Benchmark(Baseline = true)]
    public int Loop()
    {
        ReadOnlySpan<byte> needle = Needle;
        for (int i = 0; i <= text.Length - needle.Length; i++)
        {
            if (text[i] == needle[0] && text[i + 1] == needle[1] && text[i + 2] == needle[2])
                return i;
        }
        return -1;
    }
    // #endregion loop

    // #region vector
    [Benchmark]
    public int Vector()
    {
        ReadOnlySpan<byte> span = text;
        ReadOnlySpan<byte> needle = Needle;
        int last = needle.Length - 1;
        var first = Vector256.Create(needle[0]); // 32 copies of 'c'
        var end = Vector256.Create(needle[last]); // 32 copies of 't'

        int i = 0;
        for (; i <= span.Length - last - Vector256<byte>.Count; i += Vector256<byte>.Count)
        {
            // 32 positions at once: where is the first letter, and the last letter where it should be?
            var matches =
                Vector256.Equals(first, Vector256.Create(span.Slice(i, 32)))
                & Vector256.Equals(end, Vector256.Create(span.Slice(i + last, 32)));

            // One bit per position; check the candidates one by one
            for (uint bits = matches.ExtractMostSignificantBits(); bits != 0; bits &= bits - 1)
            {
                int candidate = i + BitOperations.TrailingZeroCount(bits);
                if (span.Slice(candidate, needle.Length).SequenceEqual(needle))
                    return candidate;
            }
        }
        int rest = span[i..].IndexOf(needle); // the last few bytes, fewer than 32
        return rest < 0 ? -1 : i + rest;
    }
    // #endregion vector

    // #region library
    [Benchmark]
    public int Library() => text.AsSpan().IndexOf(Needle);
    // #endregion library
}
