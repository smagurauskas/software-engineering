using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

// Every benchmark runs twice: compiled at run time by the JIT, and compiled
// ahead of time to native code (NativeAOT).
//
//   dotnet run -c Release                       pick benchmarks from a menu
//   dotnet run -c Release -- --filter '*Simd*'  run some of them
//   dotnet run -c Release -- --filter '*'       run all (takes about an hour and a half)
//   dotnet run -c Release -- startup            compare the startup of JIT and NativeAOT
//   dotnet run -c Release -- latency            the slowest messages, with and without allocations
//
// NativeAOT on Windows needs the C++ build tools of Visual Studio, and
// vswhere.exe (in "C:\Program Files (x86)\Microsoft Visual Studio\Installer") on PATH.
var config = DefaultConfig
    .Instance.AddJob(Job.Default.WithRuntime(CoreRuntime.Core10_0).WithId("JIT"))
    .AddJob(Job.Default.WithRuntime(NativeAotRuntime.Net10_0).WithId("NativeAOT"))
    .HideColumns(Column.Error, Column.StdDev, Column.RatioSD, Column.Runtime, Column.Gen0, Column.Gen1, Column.Gen2)
    .WithOrderer(new BenchmarkDotNet.Order.DefaultOrderer(BenchmarkDotNet.Order.SummaryOrderPolicy.Declared))
    .WithArtifactsPath("BenchmarkReports");

if (args is ["startup"])
{
    StartupComparison.Run(FindProjectDirectory());
    return;
}

if (args is ["latency"])
{
    TailLatency.Run(FindProjectDirectory());
    return;
}

var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);

// The lecture slides include results/<benchmark>.md, and results/environment.md
// names the machine they were measured on
var results = Path.Combine(FindProjectDirectory(), "results");
Directory.CreateDirectory(results);
foreach (var summary in summaries.Where(s => s.Reports.Length > 0))
{
    var (environment, table) = SplitReport(summary);
    File.WriteAllText(Path.Combine(results, $"{summary.BenchmarksCases[0].Descriptor.Type.Name}.md"), table);
    File.WriteAllText(Path.Combine(results, "environment.md"), environment);
}

// The GitHub markdown report is an environment block in ``` followed by the table
static (string Environment, string Table) SplitReport(Summary summary)
{
    var log = new AccumulationLogger();
    MarkdownExporter.GitHub.ExportToLog(summary, log);
    var lines = log.GetLog().ReplaceLineEndings("\n").Split('\n');

    var environment = lines.TakeWhile(l => !l.StartsWith('|')).Where(l => l.Trim().Length > 0 && l != "```");
    // Without the empty row BenchmarkDotNet puts between the jobs
    var table = lines.Where(l => l.StartsWith('|') && l.Trim('|', ' ').Length > 0);
    return (
        "```text\n" + string.Join('\n', environment) + "\n```\n",
        string.Join('\n', table) + "\n"
    );
}

static string FindProjectDirectory()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Benchmarks.csproj")))
        directory = directory.Parent;
    return directory?.FullName ?? Directory.GetCurrentDirectory();
}
