| Method             | Job       | Mean     | Ratio | 
|------------------- |---------- |---------:|------:|
| FillArray          | JIT       | 278.6 μs |  1.00 | 
| FillSpan           | JIT       | 278.4 μs |  1.00 | 
| FillMemorySpanOnce | JIT       | 277.2 μs |  1.00 | 
| FillArray          | NativeAOT | 278.2 μs |  1.00 | 
| FillSpan           | NativeAOT | 293.1 μs |  1.05 | 
| FillMemorySpanOnce | NativeAOT | 282.1 μs |  1.02 | 
