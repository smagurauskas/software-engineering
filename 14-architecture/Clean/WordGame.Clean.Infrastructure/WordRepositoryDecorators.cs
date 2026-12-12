using System.Diagnostics;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using WordGame.Clean.Application;
using WordGame.Clean.Domain;

namespace WordGame.Clean.Infrastructure;

// #region cached
// A decorator: implements the same interface as the class it wraps, and adds caching.
// Neither the wrapped repository nor its callers change.
public class CachedWordRepository(IWordRepository inner, IMemoryCache cache) : IWordRepository
{
    public async Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellation = default) =>
        (await cache.GetOrCreateAsync("words", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return inner.GetAllAsync(cancellation);
        }))!;
}
// #endregion cached

// #region timed
// Another decorator, for telemetry: logs how long loading the words took
public partial class TimedWordRepository(IWordRepository inner, ILogger<TimedWordRepository> logger) : IWordRepository
{
    public async Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellation = default)
    {
        var started = Stopwatch.GetTimestamp();
        var words = await inner.GetAllAsync(cancellation);
        WordsLoaded(logger, words.Count, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        return words;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Loaded {Count} words in {ElapsedMs} ms")]
    private static partial void WordsLoaded(ILogger logger, int count, double elapsedMs);
}
// #endregion timed
