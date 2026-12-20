| Method            | Job       | Mean     | Median   | Ratio | Allocated   | Alloc Ratio |
|------------------ |---------- |---------:|---------:|------:|------------:|------------:|
| NewArrayEachTime  | JIT       | 67.33 ms | 62.82 ms |  1.02 | 400240000 B |        1.00 |
| RentFromArrayPool | JIT       | 59.75 ms | 58.90 ms |  0.91 |           - |        0.00 |
| NewArrayEachTime  | NativeAOT | 62.70 ms | 61.23 ms |  1.00 | 400240000 B |       1.000 |
| RentFromArrayPool | NativeAOT | 57.02 ms | 56.95 ms |  0.91 |        65 B |       0.000 |
