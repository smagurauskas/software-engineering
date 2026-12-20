| Method                      | Job       | Mean       | Ratio | 
|---------------------------- |---------- |-----------:|------:|
| TotalMassArrayOfStructs     | JIT       | 4,648.3 μs |  1.00 | 
| TotalMassStructOfArrays     | JIT       | 2,871.6 μs |  0.62 | 
| TotalMassStructOfArraysSimd | JIT       |   365.0 μs |  0.08 | 
| TotalMassArrayOfStructs     | NativeAOT | 4,763.0 μs |  1.00 | 
| TotalMassStructOfArrays     | NativeAOT | 2,872.4 μs |  0.60 | 
| TotalMassStructOfArraysSimd | NativeAOT |   362.3 μs |  0.08 | 
