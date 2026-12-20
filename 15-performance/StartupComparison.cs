using System.Diagnostics;

// Publishes Startup/Hello with the JIT and with NativeAOT, and starts each one
// several times: BenchmarkDotNet measures code after warm-up, but a process
// that starts, does a little and exits pays for its startup every time.
public static class StartupComparison
{
    private const int Runs = 20;

    public static void Run(string projectDirectory)
    {
        var hello = Path.Combine(projectDirectory, "Startup", "Hello");
        var output = Path.Combine(projectDirectory, "bin", "startup");

        // #region publish
        var jit = Publish(hello, Path.Combine(output, "jit"), "-p:PublishAot=false");
        var aot = Publish(hello, Path.Combine(output, "aot"), "-p:PublishAot=true");
        // #endregion publish

        var rows = new[] { Measure("JIT", jit), Measure("NativeAOT", aot) };
        var table = string.Join(
            '\n',
            [
                "| Job | Start to exit (median) | Memory used | Files to deploy |",
                "|---|---:|---:|---:|",
                .. rows.Select(r => $"| {r.Name} | {r.Milliseconds:F1} ms | {r.Megabytes:F1} MB | {r.FilesMegabytes:F1} MB{r.Note} |"),
            ]
        );

        File.WriteAllText(Path.Combine(projectDirectory, "results", "Startup.md"), table + "\n");
        Console.WriteLine(table);
    }

    private static string Publish(string project, string output, string mode)
    {
        Execute("dotnet", $"publish \"{project}\" -c Release -r {RuntimeId()} -o \"{output}\" {mode}");
        return Path.Combine(output, OperatingSystem.IsWindows() ? "Hello.exe" : "Hello");
    }

    private static (string Name, double Milliseconds, double Megabytes, double FilesMegabytes, string Note) Measure(
        string name,
        string executable
    )
    {
        for (int i = 0; i < 3; i++) // warm-up: the files are in the OS cache afterwards
            Execute(executable, "");

        var times = new List<double>();
        long workingSet = 0;
        for (int i = 0; i < Runs; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            var lines = Execute(executable, "");
            times.Add(stopwatch.Elapsed.TotalMilliseconds);
            workingSet = long.Parse(lines[^1]);
        }
        times.Sort();

        var files = new DirectoryInfo(Path.GetDirectoryName(executable)!)
            .EnumerateFiles()
            .Where(f => f.Extension != ".pdb")
            .Sum(f => f.Length);
        var note = name == "JIT" ? " + the .NET runtime" : "";
        return (name, times[Runs / 2], workingSet / 1e6, files / 1e6, note);
    }

    private static string[] Execute(string fileName, string arguments)
    {
        using var process = Process.Start(
            new ProcessStartInfo(fileName, arguments) { RedirectStandardOutput = true, UseShellExecute = false }
        )!;
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"{fileName} {arguments} failed:\n{output}");
        return output.Trim().ReplaceLineEndings("\n").Split('\n');
    }

    private static string RuntimeId() =>
        System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier;
}
