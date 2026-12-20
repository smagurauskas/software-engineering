| Method                  | Job       | Mean       | Median     | Ratio | Allocated  | Alloc Ratio |
|------------------------ |---------- |-----------:|-----------:|------:|-----------:|------------:|
| StringWithConcatenation | JIT       | 145.745 μs | 144.156 μs |  1.01 | 2773.88 KB |       1.000 |
| StringWithStringBuilder | JIT       |   4.204 μs |   4.166 μs |  0.03 |   14.37 KB |       0.005 |
| StringWithConcatenation | NativeAOT | 115.410 μs | 110.124 μs |  1.01 | 2773.88 KB |       1.000 |
| StringWithStringBuilder | NativeAOT |   6.173 μs |   6.211 μs |  0.05 |   14.37 KB |       0.005 |
