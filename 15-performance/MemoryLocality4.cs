using System.Runtime.Intrinsics;
using BenchmarkDotNet.Attributes;

public class MemoryLocality4
{
    private const int Count = 4_000_000;

    // #region data
    // 8 fields of 4 bytes: 32 bytes, two particles per cache line
    public struct Particle
    {
        public float X, Y, Z;
        public float VelocityX, VelocityY, VelocityZ;
        public float Mass, Charge;
    }

    // Array of structs: all fields of a particle together (128 MB)
    private readonly Particle[] particles = new Particle[Count];

    // Struct of arrays: one array per field (16 MB each; only Mass shown)
    private readonly float[] masses = new float[Count];
    // #endregion data

    [GlobalSetup]
    public void Setup()
    {
        for (int i = 0; i < Count; i++)
        {
            particles[i] = new Particle { X = i, Y = i, Z = i, Mass = i % 100, Charge = 1 };
            masses[i] = i % 100;
        }
    }

    // #region benchmark
    // #region aos
    [Benchmark(Baseline = true)]
    public float TotalMassArrayOfStructs()
    {
        float total = 0;
        for (int i = 0; i < particles.Length; i++)
            total += particles[i].Mass;
        return total;
    }
    // #endregion aos

    // #region soa
    [Benchmark]
    public float TotalMassStructOfArrays()
    {
        float total = 0;
        for (int i = 0; i < masses.Length; i++)
            total += masses[i];
        return total;
    }
    // #endregion soa

    // #region simd
    [Benchmark]
    public float TotalMassStructOfArraysSimd()
    {
        ReadOnlySpan<float> span = masses;
        var totals = Vector256<float>.Zero; // 8 sums at once
        int i = 0;
        for (; i <= span.Length - Vector256<float>.Count; i += Vector256<float>.Count)
            totals += Vector256.Create(span.Slice(i, Vector256<float>.Count));

        float total = Vector256.Sum(totals);
        for (; i < span.Length; i++)
            total += span[i];
        return total;
    }
    // #endregion simd
    // #endregion benchmark
}
