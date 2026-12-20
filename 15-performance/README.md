# 15th lecture supplemental material

Benchmarks for the performance lecture, run with [BenchmarkDotNet](https://benchmarkdotnet.org/).
Each one runs twice: with the JIT, and compiled ahead of time with NativeAOT.

```sh
dotnet run -c Release                       # pick benchmarks from a menu
dotnet run -c Release -- --filter '*Simd*'  # run some of them
dotnet run -c Release -- --filter '*'       # run all, about an hour and a half
dotnet run -c Release -- startup            # startup time and memory of Startup/Hello, JIT vs NativeAOT
dotnet run -c Release -- latency            # the slowest messages, with and without allocations
```

NativeAOT on Windows needs the "Desktop development with C++" tools of Visual Studio,
and `vswhere.exe` (in `C:\Program Files (x86)\Microsoft Visual Studio\Installer`) on `PATH`.

A run writes a table per benchmark to `results/`, and the machine it ran on to
`results/environment.md`. The lecture slides include these files, so commit them
after a run on a quiet machine. The full BenchmarkDotNet reports go to
`BenchmarkReports/`, which is not committed.
