| Method         | Job       | Mean      | Median    | Ratio | 
|--------------- |---------- |----------:|----------:|------:|
| IntsInOrder    | JIT       |  3.399 ms |  3.400 ms |  1.00 | 
| ShortsShuffled | JIT       | 11.708 ms | 11.679 ms |  3.44 | 
| IntsShuffled   | JIT       | 35.267 ms | 35.149 ms | 10.38 | 
| LongsShuffled  | JIT       | 51.442 ms | 51.047 ms | 15.14 | 
| IntsInOrder    | NativeAOT |  4.202 ms |  4.083 ms |  1.01 | 
| ShortsShuffled | NativeAOT | 12.336 ms | 11.805 ms |  2.95 | 
| IntsShuffled   | NativeAOT | 29.603 ms | 29.485 ms |  7.08 | 
| LongsShuffled  | NativeAOT | 46.131 ms | 45.800 ms | 11.04 | 
