using BenchmarkDotNet.Attributes;

public class Devirtualization
{
    // #region shapes
    public interface IShape
    {
        double Area();
    }

    public sealed class Circle(double radius) : IShape
    {
        public double Area() => Math.PI * radius * radius;
    }

    public sealed class Square(double side) : IShape
    {
        public double Area() => side * side;
    }
    // #endregion shapes

    // 1,000 shapes, small enough to stay in the L1 cache, summed 1,000 times
    private const int Count = 1_000;
    private const int Passes = 1_000;
    private readonly IShape[] shapes = new IShape[Count];
    private readonly Circle[] circles = new Circle[Count];

    [GlobalSetup]
    public void Setup()
    {
        for (int i = 0; i < Count; i++)
            shapes[i] = circles[i] = new Circle(i % 10);
        shapes[^1] = new Square(2); // almost all circles, but not all
    }

    // #region benchmark
    [Benchmark(Baseline = true)]
    public double ThroughInterface()
    {
        double total = 0;
        for (int pass = 0; pass < Passes; pass++)
            foreach (var shape in shapes) // IShape[]: which Area() is called?
                total += shape.Area();
        return total;
    }

    [Benchmark]
    public double Direct()
    {
        double total = 0;
        for (int pass = 0; pass < Passes; pass++)
            foreach (var circle in circles) // Circle[]: always Circle.Area()
                total += circle.Area();
        return total;
    }
    // #endregion benchmark
}
