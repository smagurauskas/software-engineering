| Method         | Job       | Mean       | Ratio | 
|--------------- |---------- |-----------:|------:|
| BranchRandom   | JIT       | 3,006.5 μs |  1.00 | 
| BranchSorted   | JIT       |   317.2 μs |  0.11 | 
| NoBranchRandom | JIT       |   522.5 μs |  0.17 | 
| NoBranchSorted | JIT       |   530.5 μs |  0.18 | 
| BranchRandom   | NativeAOT | 3,098.5 μs |  1.00 | 
| BranchSorted   | NativeAOT |   430.4 μs |  0.14 | 
| NoBranchRandom | NativeAOT |   516.9 μs |  0.17 | 
| NoBranchSorted | NativeAOT |   512.4 μs |  0.17 | 
