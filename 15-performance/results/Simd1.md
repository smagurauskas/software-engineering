| Method       | Job       | Mean      | Ratio | 
|------------- |---------- |----------:|------:|
| Scalar       | JIT       | 222.28 μs |  1.00 | 
| Vector256Sum | JIT       |  58.06 μs |  0.26 | 
| Vector128Sum | JIT       | 112.63 μs |  0.51 | 
| Vector512Sum | JIT       |  36.28 μs |  0.16 | 
| LinqSum      | JIT       |  56.44 μs |  0.25 | 
| Scalar       | NativeAOT | 224.17 μs |  1.00 | 
| Vector256Sum | NativeAOT |  56.47 μs |  0.25 | 
| Vector128Sum | NativeAOT | 111.78 μs |  0.50 | 
| Vector512Sum | NativeAOT |  34.54 μs |  0.15 | 
| LinqSum      | NativeAOT |  56.20 μs |  0.25 | 
