using System.Buffers.Text;
using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class MessageParsing
{
    // A sensor reading as it arrives from the network: key=value fields, | after each
    private readonly byte[] message = "v=2|type=reading|name=PUMP7|on=1|count=100|temp=21.75|"u8.ToArray();

    [GlobalSetup]
    public void Check()
    {
        var slow = Strings();
        var fast = Bytes();
        if (slow.On != fast.On || slow.Count != fast.Count || slow.Temperature != fast.Hundredths / 100m || Name(fast.Name) != slow.Name)
            throw new InvalidOperationException("The parsers disagree");
    }

    private static string Name(ulong packed) => Encoding.ASCII.GetString(BitConverter.GetBytes(packed)).TrimEnd('\0');

    // #region strings
    public record ReadingClass(string Name, bool On, int Count, decimal Temperature);

    [Benchmark(Baseline = true)]
    public ReadingClass Strings()
    {
        string name = "";
        bool on = false;
        int count = 0;
        decimal temperature = 0;

        foreach (var field in Encoding.ASCII.GetString(message).Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = field.Split('=');
            switch (parts[0])
            {
                case "name": name = parts[1]; break;
                case "on": on = parts[1] == "1"; break;
                case "count": count = int.Parse(parts[1]); break;
                case "temp": temperature = decimal.Parse(parts[1], CultureInfo.InvariantCulture); break;
            }
        }
        return new ReadingClass(name, on, count, temperature);
    }
    // #endregion strings

    // #region bytes
    // #region parse
    // Name: up to 8 ASCII bytes packed into a number. Temperature: in 1/100ths
    public readonly record struct ReadingStruct(ulong Name, bool On, int Count, long Hundredths);

    [Benchmark]
    public ReadingStruct Bytes()
    {
        ulong name = 0;
        bool on = false;
        int count = 0;
        long temperature = 0;
        ReadOnlySpan<byte> rest = message;
        while (rest.Length > 0)
        {
            int equals = rest.IndexOf((byte)'=');
            int end = rest.IndexOf((byte)'|');
            ReadOnlySpan<byte> key = rest[..equals], value = rest[(equals + 1)..end];
            if (key.SequenceEqual("name"u8))
                for (int i = 0; i < value.Length && i < 8; i++)
                    name |= (ulong)value[i] << (8 * i);
            else if (key.SequenceEqual("on"u8))
                on = value[0] == (byte)'1';
            else if (key.SequenceEqual("count"u8))
                Utf8Parser.TryParse(value, out count, out _);
            else if (key.SequenceEqual("temp"u8))
                temperature = ParseHundredths(value);
            rest = rest[(end + 1)..];
        }
        return new ReadingStruct(name, on, count, temperature);
    }
    // #endregion parse

    // "21.75" -> 2175: digits are read into an integer, no decimal type
    private static long ParseHundredths(ReadOnlySpan<byte> text)
    {
        long result = 0;
        int decimals = -1;
        foreach (var c in text)
        {
            if (c == (byte)'.')
                decimals = 0;
            else
            {
                result = result * 10 + (c - '0');
                if (decimals >= 0)
                    decimals++;
            }
        }
        for (int i = Math.Max(decimals, 0); i < 2; i++)
            result *= 10;
        return result;
    }
    // #endregion bytes
}
