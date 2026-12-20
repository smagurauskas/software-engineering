| Method    | Job       | Placement    | Mean      | 
|---------- |---------- |------------- |----------:|
| RoundTrip | JIT       | NotPinned    |  50.84 ns | 
| RoundTrip | NativeAOT | NotPinned    |  39.01 ns | 
| RoundTrip | JIT       | OtherChiplet | 186.08 ns | 
| RoundTrip | NativeAOT | OtherChiplet | 176.69 ns | 
| RoundTrip | JIT       | SameChiplet  |  77.94 ns | 
| RoundTrip | NativeAOT | SameChiplet  |  78.72 ns | 
| RoundTrip | JIT       | SameCore     |  50.37 ns | 
| RoundTrip | NativeAOT | SameCore     |  47.30 ns | 
