// The smallest useful program: start, do a little work, report memory, exit
var words = new[] { "the", "quick", "brown", "fox" };
Console.WriteLine(string.Join(' ', words.Select(w => w.ToUpperInvariant())));

// Read by StartupComparison: the memory the process uses right before exiting
Console.WriteLine(Environment.WorkingSet);
