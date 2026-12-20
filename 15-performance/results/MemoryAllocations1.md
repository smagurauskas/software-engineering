| Method                | Job       | Mean     | Median   | Ratio | Allocated | Alloc Ratio |
|---------------------- |---------- |---------:|---------:|------:|----------:|------------:|
| AllocateIncrementally | JIT       | 4.506 ms | 4.502 ms |  1.00 |     16 MB |        1.00 |
| AllocateWithCapacity  | JIT       | 1.455 ms | 1.463 ms |  0.32 |   5.72 MB |        0.36 |
| AllocateIncrementally | NativeAOT | 5.214 ms | 5.339 ms |  1.00 |     16 MB |        1.00 |
| AllocateWithCapacity  | NativeAOT | 1.730 ms | 1.725 ms |  0.33 |   5.72 MB |        0.36 |
