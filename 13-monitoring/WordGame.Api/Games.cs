using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace WordGame.Api;

public record NewGame(List<string> Words, int ExperiencePerWord);

public partial class Games
{
    // #region endpoint
    public static async Task<NewGame> Start(
        WordGameContext db, IOptions<GameOptions> options, GameMetrics metrics, ILogger<Games> logger)
    {
        var requested = options.Value.WordsPerGame;
        var words = await db.Words
            .OrderBy(_ => EF.Functions.Random())
            .Take(requested)
            .Select(w => w.English)
            .ToListAsync();

        if (words.Count < requested)
        {
            NotEnoughWords(logger, requested, words.Count);
        }

        GameStarted(logger, words.Count);
        metrics.GameStarted();
        return new NewGame(words, options.Value.ExperiencePerWord);
    }
    // #endregion endpoint

    // #region log-messages
    // The message is a template, not a formatted string: WordCount is kept as a separate
    // field of the log record, so logs can be filtered and aggregated by it
    [LoggerMessage(Level = LogLevel.Information, Message = "Started a game with {WordCount} words")]
    private static partial void GameStarted(ILogger logger, int wordCount);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "A game needs {Requested} words, but only {Available} are available")]
    private static partial void NotEnoughWords(ILogger logger, int requested, int available);
    // #endregion log-messages
}

// #region metrics
// Custom metrics of the application. IMeterFactory (registered by the host) creates the meter,
// so tests can listen to it without seeing the measurements of other tests.
public class GameMetrics
{
    public const string MeterName = "WordGame.Api";

    private readonly Counter<long> gamesStarted;

    public GameMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(MeterName);
        gamesStarted = meter.CreateCounter<long>(
            "wordgame.games.started", unit: "{game}", description: "Number of games started");
    }

    public void GameStarted() => gamesStarted.Add(1);
}
// #endregion metrics
