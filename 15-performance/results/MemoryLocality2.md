| Method      | Job       | Mean       | Ratio | Allocated  | Alloc Ratio |
|------------ |---------- |-----------:|------:|-----------:|------------:|
| StructArray | JIT       |   152.7 μs |  1.00 |  390.69 KB |        1.00 |
| ClassArray  | JIT       |   737.1 μs |  4.84 | 3125.11 KB |        8.00 |
| StructArray | NativeAOT |   160.9 μs |  1.00 |  390.73 KB |        1.00 |
| ClassArray  | NativeAOT | 1,057.2 μs |  6.58 | 3125.19 KB |        8.00 |
