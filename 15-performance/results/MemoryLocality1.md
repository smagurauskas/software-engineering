| Method            | Job       | Mean      | Ratio | Allocated | Alloc Ratio |
|------------------ |---------- |----------:|------:|----------:|------------:|
| HeapArray         | JIT       | 164.53 μs |  1.02 |  400066 B |        1.00 |
| StackArray        | JIT       |  62.30 μs |  0.38 |         - |        0.00 |
| HeapArrayBoxedSum | JIT       | 416.80 μs |  2.57 | 2800066 B |        7.00 |
| HeapArray         | NativeAOT | 161.34 μs |  1.00 |  400108 B |        1.00 |
| StackArray        | NativeAOT |  61.62 μs |  0.38 |         - |        0.00 |
| HeapArrayBoxedSum | NativeAOT | 529.90 μs |  3.29 | 2800107 B |        7.00 |
