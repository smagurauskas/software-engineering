| Method                | Job       | Mean        | Ratio | 
|---------------------- |---------- |------------:|------:|
| SortedDictionaryQueue | JIT       | 19,508.2 μs |  1.00 | 
| ArrayQueue            | JIT       |    290.7 μs |  0.01 | 
| SortedDictionaryQueue | NativeAOT | 24,484.7 μs |  1.00 | 
| ArrayQueue            | NativeAOT |    333.3 μs |  0.01 | 
